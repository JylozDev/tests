namespace Models.Data.Settlement;

public class SettlementCashDatabaseData : CompositeData
{
	public readonly IPrimitiveData<Int32> TaxCashAmount; //Field offset: 0x20
	public readonly IPrimitiveData<Int64> TaxCooldownStartTs; //Field offset: 0x28
	public readonly IPrimitiveData<Int32> TaxBonusAmount; //Field offset: 0x30
	public readonly IPrimitiveData<Int32> LaunderingTaxAmount; //Field offset: 0x38
	public readonly IPrimitiveData<Int32> PurchaseTaxAmount; //Field offset: 0x40
	public readonly IPrimitiveData<Int32> CashLockedAmount; //Field offset: 0x48
	public readonly IPrimitiveData<Int64> CashLockEndTs; //Field offset: 0x50
	public readonly IPrimitiveData<Int32> CashAmount; //Field offset: 0x58

	public SettlementCashDatabaseData() { }

}

