namespace Models.Utils.Extensions;

[Extension]
public static class DefenseBlockExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IPlotBuildingDefenseBlockModuleSlotModel`1<DefenseBlockDefenseModuleDescription>, Boolean> <>9__3_0; //Field offset: 0x8
		public static Func<IPlotBuildingDefenseBlockModuleSlotModel`1<DefenseBlockSpecialModuleDescription>, Boolean> <>9__3_1; //Field offset: 0x10
		public static Func<DefenseBlockDescription, Int32> <>9__5_0; //Field offset: 0x18
		public static Func<String, Int32, DefenseBlockModuleSlotDescription> <>9__5_1; //Field offset: 0x20
		public static Func<DefenseBlockDescription, Int32> <>9__6_0; //Field offset: 0x28
		public static Func<String, Int32, DefenseBlockModuleSlotDescription> <>9__6_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal int <BuildDefenseModuleSlotsEnum>b__5_0(DefenseBlockDescription description) { }

		internal DefenseBlockModuleSlotDescription <BuildDefenseModuleSlotsEnum>b__5_1(string id, int index) { }

		internal int <BuildSpecialModuleSlotsEnum>b__6_0(DefenseBlockDescription description) { }

		internal DefenseBlockModuleSlotDescription <BuildSpecialModuleSlotsEnum>b__6_1(string id, int index) { }

		internal bool <HasModulesInside>b__3_0(IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> slot) { }

		internal bool <HasModulesInside>b__3_1(IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slot) { }

	}


	public static ReadOnlyEnum<DefenseBlockModuleSlotDescription> BuildDefenseModuleSlotsEnum(ReadOnlyEnum<DefenseBlockDescription> defenseBlocks) { }

	public static DefenseBlockEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator) { }

	public static LocationDefenseBlockDescription BuildLocationDescription(int index, DefenseBlockEntityIds entityIds, Vector3 worldPosition, Quaternion worldOrientation, PlotDefenseBlockDescription plotDefenseBlockDescription, DefenseBlockDescription description) { }

	public static ReadOnlyEnum<DefenseBlockModuleSlotDescription> BuildSpecialModuleSlotsEnum(ReadOnlyEnum<DefenseBlockDescription> defenseBlocks) { }

	public static int CalculatePlotDefensePoints(DefenseBlockPrivateModel defenseBlockModel, SettlementBonusModel settlementBonusModel, PlotModel plotModel) { }

	public static int CalculateSettlementBonusDefensePointsForLocationEntity(DefenseBlockPrivateModel defenseBlockModel, SettlementBonusModel settlementBonusModel) { }

	public static int CalculateSettlementBonusDefensePointsForPlotBuilding(DefenseBlockPrivateModel defenseBlockModel, SettlementBonusModel settlementBonusModel, PlotModel plotModel) { }

	public static int CalculateSettlementLocationDefensePoints(DefenseBlockPrivateModel defenseBlockModel, SettlementBonusModel settlementBonusModel) { }

	[Extension]
	public static bool CheckInteract(DefenseBlockPublicModel publicModel) { }

	public static int GetAssetsValue(DefenseBlockPrivateModel defenseBlockPrivateModel) { }

	public static bool HasModulesInside(DefenseBlockPrivateModel privateModel) { }

	public static bool TryGetDefensePointsBonus(SettlementBonusModel settlementBonusModel, out SettlementBuildingDefensePointsBonusDescription defensePointsBonus) { }

	public static void UpdatePlotDefensePoints(DefenseBlockPrivateModel defenseBlockPrivateModel, PlotModel plotModel, SettlementBonusModel settlementBonusModel) { }

	public static void UpdateSettlementLocationDefensePoints(DefenseBlockPrivateModel defenseBlockPrivateModel, SettlementBonusModel settlementBonusModel) { }

}

