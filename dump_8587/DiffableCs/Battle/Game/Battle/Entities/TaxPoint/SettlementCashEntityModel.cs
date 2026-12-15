namespace Game.Battle.Entities.TaxPoint;

public class SettlementCashEntityModel : IEntityModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SettlementCashModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TriggerFirstLookMarkerModel <TriggerFirstLookMarkerModel>k__BackingField; //Field offset: 0x20

	public override int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public SettlementCashModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TriggerFirstLookMarkerModel TriggerFirstLookMarkerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SettlementCashEntityModel(int id, SettlementCashModel serverModel) { }

	[CompilerGenerated]
	public override int get_Id() { }

	[CompilerGenerated]
	public SettlementCashModel get_ServerModel() { }

	[CompilerGenerated]
	public TriggerFirstLookMarkerModel get_TriggerFirstLookMarkerModel() { }

}

