namespace RideLedger.Domain.Ledger;

/// <summary>
/// Source type for ledger entries to identify the transaction origin.
/// </summary>
public enum SourceType
{
    /// <summary>
    /// Entry created from a ride charge
    /// </summary>
    RideCharge = 1,

    /// <summary>
    /// Entry created from a payment receipt
    /// </summary>
    Payment = 2,

    /// <summary>
    /// Entry created from an invoice generation
    /// </summary>
    Invoice = 3,

    /// <summary>
    /// Entry created from a manual adjustment (admin)
    /// </summary>
    Adjustment = 4
}
