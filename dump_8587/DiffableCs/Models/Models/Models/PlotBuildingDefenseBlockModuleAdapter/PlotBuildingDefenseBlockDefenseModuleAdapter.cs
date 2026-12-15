namespace Models.Models.PlotBuildingDefenseBlockModuleAdapter;

public class PlotBuildingDefenseBlockDefenseModuleAdapter : IPlotBuildingDefenseBlockModuleAdapter<DefenseBlockDefenseModuleDescription>
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10
	private readonly SettlementBonusModel _settlementBonusModel; //Field offset: 0x18

	public PlotBuildingDefenseBlockDefenseModuleAdapter(WorldEntitiesModel worldEntitiesModel, SettlementBonusModel settlementBonusModel) { }

	public override bool CheckSetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> slotModel, InventoryItemDescription item, out bool alreadyContainsSameTypeModule) { }

	public override bool IsSameItems(IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> firstSlotModel, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> secondSlotModel) { }

	public override void SetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> slotModel, InventoryItemDescription item) { }

	public override bool TryGetItem(IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> slotModel, out InventoryItemDescription item) { }

	public override bool TryGetSlotModel(int defenseBlockPrivateModelEntityId, DefenseBlockModuleSlotDescription slot, out IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription>& slotModel) { }

	public override void UnsetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> slotModel) { }

	private void UpdateDefensePoints(int defenseBlockPrivateModelEntityId) { }

}

