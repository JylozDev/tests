namespace Game.Battle.Entities.Npc;

public class BattleNpcModel : IEntityModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InventoryItemDescription, InventoryItemCellsSize> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal InventoryItemCellsSize <.ctor>b__5_0(InventoryItemDescription item) { }

	}

	[CompilerGenerated]
	private readonly LocationNpcDescription <NpcDescription>k__BackingField; //Field offset: 0x10
	public readonly VigilantNpcModel VigilantNpcModel; //Field offset: 0x18
	public readonly TraderInventoryModel TraderInventoryModel; //Field offset: 0x20

	public override int Id
	{
		 get { } //Length: 26
	}

	public bool IsTrader
	{
		 get { } //Length: 42
	}

	public bool IsVigilant
	{
		 get { } //Length: 31
	}

	public LocationNpcDescription NpcDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleNpcModel(LocationNpcDescription npcDescription, LocationDescription locationDescription, SectorDescription sectorDescription, BattleModeDescription battleMode, RegionUserSettlementModel settlementModel, VigilantNpcModel vigilantNpcModel = null) { }

	public override int get_Id() { }

	public bool get_IsTrader() { }

	public bool get_IsVigilant() { }

	[CompilerGenerated]
	public LocationNpcDescription get_NpcDescription() { }

}

