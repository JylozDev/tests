namespace Models.Data;

public static class PlotDataBuilder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OutbuildingSlotDescription, DatabaseBuilderLootData> <>9__4_0; //Field offset: 0x8
		public static Func<OutbuildingSlotDescription, OutbuildingData> <>9__5_0; //Field offset: 0x10
		public static Func<OutbuildingSlotDescription, BuildingLootData> <>9__5_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal OutbuildingData <BuildClient>b__5_0(OutbuildingSlotDescription description) { }

		internal BuildingLootData <BuildClient>b__5_1(OutbuildingSlotDescription description) { }

		internal DatabaseBuilderLootData <BuildOutbuildingLoots>b__4_0(OutbuildingSlotDescription _) { }

	}


	public static DatabaseBuilderLootData BuildBuilderLoot() { }

	public static ClanBonusData BuildClanBonus() { }

	public static PlotData BuildClient(PlotSlotDescription plotSlotDescription) { }

	public static DatabaseCompoundWallData BuildCompoundWall() { }

	public static ReferenceMapData<OutbuildingSlotDescription, DatabaseBuilderLootData> BuildOutbuildingLoots() { }

	public static TimestampData BuildVipEndTs() { }

}

