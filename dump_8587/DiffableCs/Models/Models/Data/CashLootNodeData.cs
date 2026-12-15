namespace Models.Data;

public class CashLootNodeData : CompositeData
{
	[CompilerGenerated]
	private readonly LocationCashLootNodeDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CashAmount>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Int32> CashAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationCashLootNodeDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CashLootNodeData(LocationCashLootNodeDescription description) { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CashAmount() { }

	[CompilerGenerated]
	public LocationCashLootNodeDescription get_Description() { }

}

