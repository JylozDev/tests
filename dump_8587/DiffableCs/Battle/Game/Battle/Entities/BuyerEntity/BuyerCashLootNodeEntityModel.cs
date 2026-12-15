namespace Game.Battle.Entities.BuyerEntity;

public class BuyerCashLootNodeEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly CashLootNodeModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TriggerFirstLookMarkerModel <TriggerFirstLookMarkerModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <ContainsUserCash>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private float <LastSaleTs>k__BackingField; //Field offset: 0x2C

	public bool ContainsUserCash
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float LastSaleTs
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public CashLootNodeModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TriggerFirstLookMarkerModel TriggerFirstLookMarkerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuyerCashLootNodeEntityModel(int id, CashLootNodeModel serverModel) { }

	[CompilerGenerated]
	public bool get_ContainsUserCash() { }

	[CompilerGenerated]
	public float get_LastSaleTs() { }

	[CompilerGenerated]
	public CashLootNodeModel get_ServerModel() { }

	[CompilerGenerated]
	public TriggerFirstLookMarkerModel get_TriggerFirstLookMarkerModel() { }

	[CompilerGenerated]
	public void set_ContainsUserCash(bool value) { }

	[CompilerGenerated]
	public void set_LastSaleTs(float value) { }

}

