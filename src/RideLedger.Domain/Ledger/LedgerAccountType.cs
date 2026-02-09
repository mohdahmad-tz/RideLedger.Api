namespace RideLedger.Domain.Ledger;

/// <summary>
/// General ledger account types for double-entry bookkeeping.
/// </summary>
public enum LedgerAccountType
{
    /// <summary>
    /// Accounts Receivable - Rider owes money (Asset, Debit increases)
    /// </summary>
    AccountsReceivable = 1,

    /// <summary>
    /// Cash - Money received from rider (Asset, Debit increases)
    /// </summary>
    Cash = 2,

    /// <summary>
    /// Revenue - Income from ride services (Revenue, Credit increases)
    /// </summary>
    Revenue = 3,

    /// <summary>
    /// Advance Payment Liability - Rider paid more than owed (Liability, Credit increases)
    /// </summary>
    AdvancePaymentLiability = 4
}
