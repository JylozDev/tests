namespace Models.Models.CashLootNode;

public class CashLootNodeModel
{
	private readonly IPrimitiveData<Int32> _cashAmountData; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationCashLootNodeDescription <Description>k__BackingField; //Field offset: 0x18

	public int CashAmount
	{
		 get { } //Length: 70
	}

	public LocationCashLootNodeDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CashLootNodeModel(CashLootNodeData data) { }

	public void Arrest() { }

	public bool CheckArrest() { }

	public int get_CashAmount() { }

	[CompilerGenerated]
	public LocationCashLootNodeDescription get_Description() { }

	public void PutCash(int addAmount) { }

	public void TakeCash(int amount) { }

}

