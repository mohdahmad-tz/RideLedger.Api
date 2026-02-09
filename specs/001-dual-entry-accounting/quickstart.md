# Quickstart: Dual-Entry Accounting & Invoicing Service

**Feature**: 001-dual-entry-accounting  
**Date**: 2026-02-09

## Overview

This guide provides implementation scenarios and patterns for building the dual-entry accounting service per the constitution and design specifications.

## Project Setup

### 1. Solution Structure

```bash
# Create solution and projects
dotnet new sln -n RideLedger

# Domain layer (zero dependencies)
dotnet new classlib -n RideLedger.Domain -f net10.0
dotnet sln add RideLedger.Domain

# Application layer (depends on Domain)
dotnet new classlib -n RideLedger.Application -f net10.0
dotnet sln add RideLedger.Application
dotnet add RideLedger.Application reference RideLedger.Domain

# Infrastructure layer (depends on Domain, Application)
dotnet new classlib -n RideLedger.Infrastructure -f net10.0
dotnet sln add RideLedger.Infrastructure
dotnet add RideLedger.Infrastructure reference RideLedger.Domain
dotnet add RideLedger.Infrastructure reference RideLedger.Application

# API layer (depends on all)
dotnet new web -n RideLedger.Api -f net10.0
dotnet sln add RideLedger.Api
dotnet add RideLedger.Api reference RideLedger.Domain
dotnet add RideLedger.Api reference RideLedger.Application
dotnet add RideLedger.Infrastructure reference RideLedger.Infrastructure

# Test projects
dotnet new xunit -n RideLedger.Domain.Tests -f net10.0
dotnet new xunit -n RideLedger.Application.Tests -f net10.0
dotnet new xunit -n RideLedger.Integration.Tests -f net10.0
```

### 2. Key NuGet Packages

```xml
<!-- RideLedger.Domain - NO infrastructure dependencies -->
<ItemGroup>
  <!-- NONE - domain must be pure -->
</ItemGroup>

<!-- RideLedger.Application -->
<ItemGroup>
  <PackageReference Include="FluentValidation" Version="11.*" />
</ItemGroup>

<!-- RideLedger.Infrastructure -->
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.*" />
  <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.*" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.*" />
  <PackageReference Include="Polly" Version="8.*" />
</ItemGroup>

<!-- RideLedger.Api -->
<ItemGroup>
  <PackageReference Include="Serilog.AspNetCore" Version="8.*" />
  <PackageReference Include="Serilog.Sinks.Console" Version="5.*" />
  <PackageReference Include="OpenTelemetry.Extensions.Hosting" Version="1.10.*" />
  <PackageReference Include="OpenTelemetry.Exporter.OpenTelemetryProtocol" Version="1.10.*" />
  <PackageReference Include="OpenTelemetry.Instrumentation.AspNetCore" Version="1.9.*" />
</ItemGroup>

<!-- Test Projects -->
<ItemGroup>
  <PackageReference Include="xUnit" Version="2.*" />
  <PackageReference Include="FluentAssertions" Version="6.*" />
  <PackageReference Include="Testcontainers.PostgreSql" Version="3.*" />
</ItemGroup>
```

## Implementation Patterns

### Pattern 1: Domain Entity with Encapsulation

```csharp
// Domain/Accounts/Account.cs
public sealed class Account
{
    // Private constructor prevents invalid construction
    private Account() { }
    
    // All properties have private setters
    public AccountId Id { get; private init; }
    public string Name { get; private set; }
    public AccountStatus Status { get; private set; }
    
    // Factory method enforces invariants
    public static Result<Account> Create(
        AccountId id,
        string name,
        AccountType type,
        string createdBy)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(name))
            return Result<Account>.Failure(new ValidationError("Name is required"));
        
        if (name.Length > 200)
            return Result<Account>.Failure(new ValidationError("Name max 200 characters"));
        
        // Valid construction
        var account = new Account
        {
            Id = id,
            Name = name.Trim(),
            Type = type,
            Status = AccountStatus.Active,
            Currency = Currency.USD,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = createdBy
        };
        
        return Result<Account>.Success(account);
    }
    
    // Behavior methods return Result
    public Result Deactivate(string updatedBy)
    {
        if (Status == AccountStatus.Inactive)
            return Result.Failure(new ValidationError("Account already inactive"));
        
        Status = AccountStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
        
        return Result.Success();
    }
}
```

### Pattern 2: Value Object (Immutable)

```csharp
// Domain/Ledger/Money.cs
public sealed record Money
{
    public decimal Amount { get; init; }
    public Currency Currency { get; init; }
    
    private Money() { }
    
    public static Result<Money> Create(decimal amount, Currency currency)
    {
        if (amount < 0)
            return Result<Money>.Failure(new ValidationError("Amount cannot be negative"));
        
        if (decimal.Round(amount, 2) != amount)
            return Result<Money>.Failure(new ValidationError("Amount must have max 2 decimal places"));
        
        return Result<Money>.Success(new Money { Amount = amount, Currency = currency });
    }
    
    // Operators
    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new InvalidOperationException("Cannot add different currencies");
        
        return new Money { Amount = a.Amount + b.Amount, Currency = a.Currency };
    }
}
```

### Pattern 3: Command Handler with Result Pattern

```csharp
// Application/Ledger/Commands/RecordRideChargeHandler.cs
public sealed class RecordRideChargeHandler
{
    private readonly IAccountRepository _accountRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RecordRideChargeHandler> _logger;
    
    public RecordRideChargeHandler(
        IAccountRepository accountRepository,
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        ILogger<RecordRideChargeHandler> logger)
    {
        _accountRepository = accountRepository;
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }
    
    public async Task<Result<RecordRideChargeResponse>> HandleAsync(
        RecordRideChargeCommand command,
        CancellationToken cancellationToken)
    {
        // Check idempotency first (fast path)
        var exists = await _ledgerRepository.RideChargeExistsAsync(
            command.TenantId,
            command.AccountId,
            command.RideId,
            cancellationToken);
        
        if (exists)
        {
            LogDuplicateRideCharge(command.RideId);
            return Result<RecordRideChargeResponse>.Failure(
                new ConflictError($"Ride {command.RideId} already recorded for this account"));
        }
        
        // Get account
        var accountResult = await _accountRepository.GetByIdAsync(
            command.TenantId,
            command.AccountId,
            cancellationToken);
        
        if (accountResult.IsFailure)
            return Result<RecordRideChargeResponse>.Failure(accountResult.Error);
        
        var account = accountResult.Value;
        
        // Validate account status
        if (account.Status == AccountStatus.Inactive)
        {
            return Result<RecordRideChargeResponse>.Failure(
                new ValidationError("Account is inactive"));
        }
        
        // Create money value object
        var moneyResult = Money.Create(command.FareAmount, Currency.USD);
        if (moneyResult.IsFailure)
            return Result<RecordRideChargeResponse>.Failure(moneyResult.Error);
        
        // Create ride charge (creates ledger entries via factory)
        var rideChargeResult = RideCharge.Create(
            command.TenantId,
            command.AccountId,
            command.RideId,
            moneyResult.Value,
            command.ServiceDate,
            command.FleetId,
            command.CreatedBy);
        
        if (rideChargeResult.IsFailure)
            return Result<RecordRideChargeResponse>.Failure(rideChargeResult.Error);
        
        var (rideCharge, arEntry, revenueEntry) = rideChargeResult.Value;
        
        // Persist (single transaction)
        await _ledgerRepository.AddRideChargeAsync(rideCharge, cancellationToken);
        await _ledgerRepository.AddLedgerEntryAsync(arEntry, cancellationToken);
        await _ledgerRepository.AddLedgerEntryAsync(revenueEntry, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);
        
        LogRideChargeRecorded(command.RideId, command.FareAmount);
        
        // Map to response
        return Result<RecordRideChargeResponse>.Success(new RecordRideChargeResponse
        {
            RideChargeId = rideCharge.Id.Value,
            AccountId = account.Id.Value,
            RideId = rideCharge.RideId,
            FareAmount = rideCharge.FareAmount.Amount,
            LedgerEntries = new List<LedgerEntryDto>
            {
                new() { Id = arEntry.Id.Value, LedgerAccount = "AccountsReceivable", DebitAmount = arEntry.DebitAmount.Amount, CreditAmount = 0 },
                new() { Id = revenueEntry.Id.Value, LedgerAccount = "ServiceRevenue", DebitAmount = 0, CreditAmount = revenueEntry.CreditAmount.Amount }
            },
            CreatedAt = rideCharge.CreatedAt
        });
    }
    
    [LoggerMessage(EventId = 2001, Level = LogLevel.Warning, Message = "Duplicate ride charge attempt: {RideId}")]
    partial void LogDuplicateRideCharge(string rideId);
    
    [LoggerMessage(EventId = 1001, Level = LogLevel.Information, Message = "Ride charge recorded: {RideId}, Amount: {Amount}")]
    partial void LogRideChargeRecorded(string rideId, decimal amount);
}
```

### Pattern 4: Repository with Tenant Isolation

```csharp
// Infrastructure/Persistence/Repositories/AccountRepository.cs
public sealed class AccountRepository : IAccountRepository
{
    private readonly RideLedgerDbContext _context;
    private readonly AccountMapper _mapper;
    
    public AccountRepository(RideLedgerDbContext context, AccountMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<Result<Account>> GetByIdAsync(
        TenantId tenantId,
        AccountId accountId,
        CancellationToken cancellationToken)
    {
        // Tenant isolation enforced
        var entity = await _context.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(
                a => a.TenantId == tenantId.Value && a.Id == accountId.Value,
                cancellationToken);
        
        if (entity == null)
            return Result<Account>.Failure(new NotFoundError("Account not found"));
        
        // Map persistence entity to domain entity
        var account = _mapper.ToDomain(entity);
        return Result<Account>.Success(account);
    }
    
    public async Task AddAsync(Account account, CancellationToken cancellationToken)
    {
        var entity = _mapper.ToPersistence(account);
        await _context.Accounts.AddAsync(entity, cancellationToken);
    }
}
```

### Pattern 5: API Endpoint with Result Mapping

```csharp
// Api/Endpoints/LedgerEndpoints.cs
public static class LedgerEndpoints
{
    public static void MapLedgerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/ledger")
            .WithTags("Ledger")
            .RequireAuthorization();
        
        group.MapPost("/ride-charges", RecordRideCharge)
            .WithName("RecordRideCharge")
            .Produces<RecordRideChargeResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
    
    private static async Task<IResult> RecordRideCharge(
        RecordRideChargeRequest request,
        RecordRideChargeHandler handler,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        // Extract tenant ID from context (set by middleware)
        var tenantId = httpContext.GetTenantId();
        
        var command = new RecordRideChargeCommand
        {
            TenantId = tenantId,
            AccountId = new AccountId(request.AccountId),
            RideId = request.RideId,
            FareAmount = request.FareAmount,
            ServiceDate = request.ServiceDate,
            FleetId = request.FleetId,
            CreatedBy = httpContext.User.Identity?.Name ?? "System"
        };
        
        var result = await handler.HandleAsync(command, cancellationToken);
        
        // Map Result to IResult
        return result.Match(
            onSuccess: response => Results.Created($"/api/v1/ledger/entries/{response.RideChargeId}", response),
            onFailure: error => error switch
            {
                ValidationError => Results.BadRequest(error.ToProblemDetails()),
                NotFoundError => Results.NotFound(error.ToProblemDetails()),
                ConflictError => Results.Conflict(error.ToProblemDetails()),
                _ => Results.Problem(error.ToProblemDetails())
            });
    }
}
```

### Pattern 6: EF Core Configuration (Separate Persistence Entities)

```csharp
// Infrastructure/Persistence/Configurations/LedgerEntryEntityConfiguration.cs
public sealed class LedgerEntryEntityConfiguration : IEntityTypeConfiguration<LedgerEntryEntity>
{
    public void Configure(EntityTypeBuilder<LedgerEntryEntity> builder)
    {
        builder.ToTable("ledger_entries");
        
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");
        
        builder.Property(e => e.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();
        
        builder.Property(e => e.AccountId)
            .HasColumnName("account_id")
            .IsRequired();
        
        builder.Property(e => e.LedgerAccount)
            .HasColumnName("ledger_account")
            .HasConversion<short>()
            .IsRequired();
        
        builder.Property(e => e.DebitAmount)
            .HasColumnName("debit_amount")
            .HasColumnType("decimal(18,2)")
            .IsRequired();
        
        builder.Property(e => e.CreditAmount)
            .HasColumnName("credit_amount")
            .HasColumnType("decimal(18,2)")
            .IsRequired();
        
        builder.Property(e => e.TransactionDate)
            .HasColumnName("transaction_date")
            .IsRequired();
        
        builder.Property(e => e.SourceType)
            .HasColumnName("source_type")
            .HasConversion<short>()
            .IsRequired();
        
        builder.Property(e => e.SourceReferenceId)
            .HasColumnName("source_reference_id")
            .HasMaxLength(100)
            .IsRequired();
        
        builder.Property(e => e.Description)
            .HasColumnName("description")
            .HasMaxLength(500)
            .IsRequired();
        
        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
        
        builder.Property(e => e.CreatedBy)
            .HasColumnName("created_by")
            .HasMaxLength(100)
            .IsRequired();
        
        // Indexes
        builder.HasIndex(e => new { e.TenantId, e.AccountId })
            .HasDatabaseName("ix_ledger_entries_tenant_account");
        
        builder.HasIndex(e => new { e.TenantId, e.AccountId, e.TransactionDate })
            .HasDatabaseName("ix_ledger_entries_transaction_date");
        
        builder.HasIndex(e => new { e.TenantId, e.SourceType, e.SourceReferenceId })
            .HasDatabaseName("ix_ledger_entries_source");
        
        // Check constraint (debit XOR credit)
        builder.ToTable(t => t.HasCheckConstraint(
            "ck_ledger_entries_amount",
            "(debit_amount > 0 AND credit_amount = 0) OR (debit_amount = 0 AND credit_amount > 0)"));
    }
}
```

## Testing Patterns

### Unit Test with FluentAssertions

```csharp
public class AccountTests
{
    [Fact]
    public void Create_WithValidData_ReturnsSuccess()
    {
        // Arrange
        var id = new AccountId(Guid.NewGuid());
        var name = "Test Account";
        var type = AccountType.Individual;
        
        // Act
        var result = Account.Create(id, name, type, "test-user");
        
        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be(name);
        result.Value.Status.Should().Be(AccountStatus.Active);
    }
    
    [Fact]
    public void Create_WithEmptyName_ReturnsFailure()
    {
        // Arrange
        var id = new AccountId(Guid.NewGuid());
        
        // Act
        var result = Account.Create(id, "", AccountType.Individual, "test-user");
        
        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationError>();
    }
}
```

### Integration Test with Testcontainers

```csharp
public class RideChargeIntegrationTests : IAsyncLifetime
{
    private PostgreSqlContainer _container;
    private RideLedgerDbContext _context;
    
    public async Task InitializeAsync()
    {
        _container = new PostgreSqlBuilder().Build();
        await _container.StartAsync();
        
        var options = new DbContextOptionsBuilder<RideLedgerDbContext>()
            .UseNpgsql(_container.GetConnectionString())
            .Options;
        
        _context = new RideLedgerDbContext(options);
        await _context.Database.MigrateAsync();
    }
    
    [Fact]
    public async Task RecordRideCharge_CreatesLedgerEntries()
    {
        // Arrange
        var account = await CreateTestAccount();
        var command = new RecordRideChargeCommand { /* ... */ };
        var handler = new RecordRideChargeHandler(_accountRepo, _ledgerRepo, _unitOfWork, _logger);
        
        // Act
        var result = await handler.HandleAsync(command, CancellationToken.None);
        
        // Assert
        result.IsSuccess.Should().BeTrue();
        var entries = await _context.LedgerEntries.Where(e => e.AccountId == account.Id).ToListAsync();
        entries.Should().HaveCount(2);
        entries.Sum(e => e.DebitAmount).Should().Be(entries.Sum(e => e.CreditAmount));
    }
    
    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
        await _container.DisposeAsync();
    }
}
```

## Configuration Examples

### appsettings.json

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Database=rideledger;Username=postgres;Password=postgres"
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      }
    ]
  },
  "OpenTelemetry": {
    "ServiceName": "RideLedger.Api",
    "ExporterEndpoint": "http://localhost:4317"
  }
}
```

## Common Pitfalls to Avoid

1. **Don't use public setters on domain entities** - Violates encapsulation
2. **Don't share domain entities between layers** - Use separate persistence entities
3. **Don't use exceptions for business logic** - Use Result pattern
4. **Don't forget AsNoTracking() on read queries** - Performance killer
5. **Don't skip tenant_id filtering** - Security vulnerability
6. **Don't use Task.Result or .Wait()** - Deadlock risk
7. **Don't swallow exceptions** - Always log and rethrow or return Result
8. **Don't use double/float for money** - Use decimal
9. **Don't forget CancellationToken propagation** - Blocks graceful shutdown
10. **Don't skip idempotency checks** - Leads to duplicate charges

## Next Steps

1. Follow tasks.md for step-by-step implementation
2. Reference data-model.md for entity designs
3. Use contracts/*.md for API specifications
4. Consult constitution for architectural decisions
