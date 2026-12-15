namespace Models.References;

public static class SettlementTaxDescription
{
	public const int MaxTaxAmount = 2147483647; //Field offset: 0x0
	public const int MaxCashAmount = 2147483647; //Field offset: 0x0
	public const float CentralSectorWithoutOwnerTax = 0; //Field offset: 0x0
	public const float CentralSectorWithOwnerTax = 0; //Field offset: 0x0

	public static long CashLockDuration
	{
		 get { } //Length: 159
	}

	public static long TaxCooldown
	{
		 get { } //Length: 159
	}

	public static long get_CashLockDuration() { }

	public static long get_TaxCooldown() { }

}

