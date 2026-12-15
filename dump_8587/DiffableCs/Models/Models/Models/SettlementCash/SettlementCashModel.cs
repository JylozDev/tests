namespace Models.Models.SettlementCash;

public class SettlementCashModel
{
	private readonly SettlementCashPublicData _data; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationSettlementCashDescription <Description>k__BackingField; //Field offset: 0x18

	public long CashLockEndTs
	{
		 get { } //Length: 79
		 set { } //Length: 87
	}

	public LocationSettlementCashDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsRequesting
	{
		 get { } //Length: 79
		 set { } //Length: 88
	}

	public int TaxBonusAmount
	{
		 get { } //Length: 79
		 set { } //Length: 85
	}

	public int TaxCashAmount
	{
		 get { } //Length: 79
	}

	public long TaxCooldownEndTs
	{
		 get { } //Length: 93
	}

	public long TaxCooldownStartTs
	{
		 get { } //Length: 79
		 set { } //Length: 87
	}

	public SettlementCashModel(LocationSettlementCashDescription description, SettlementCashPublicData data) { }

	public bool CheckPutLockedCash(long now) { }

	public bool CheckPutTax(long now) { }

	public bool CheckTakeCash(long now) { }

	public void ClearTax() { }

	public long get_CashLockEndTs() { }

	[CompilerGenerated]
	public LocationSettlementCashDescription get_Description() { }

	public bool get_IsRequesting() { }

	public int get_TaxBonusAmount() { }

	public int get_TaxCashAmount() { }

	public long get_TaxCooldownEndTs() { }

	public long get_TaxCooldownStartTs() { }

	public int GetCashAmount(long now) { }

	private ValueTuple<Int32, Int32> GetCashDataActualState(long now) { }

	public int GetCashLockedAmount(long now) { }

	public void PutLockedCash(long now, int addAmount) { }

	public void PutTax(int addAmount) { }

	public void set_CashLockEndTs(long value) { }

	public void set_IsRequesting(bool value) { }

	public void set_TaxBonusAmount(int value) { }

	public void set_TaxCooldownStartTs(long value) { }

	public void TakeCash(long now, int amount) { }

}

