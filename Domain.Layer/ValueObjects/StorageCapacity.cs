namespace Domain.Layer.ValueObjects;

public class StorageCapacity
{
    public decimal Amount { get; private set; }
    public string Unit { get; private set; } // "GB", "MB", "TB"                                                                                                                                   
    public StorageCapacity(decimal amount, string unit)
    {
        Amount = amount;
        Unit = unit;
    }
}