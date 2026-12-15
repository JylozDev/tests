namespace Models.Models.PlotBuildingDefenseBlockModuleSlotsModel;

public static class PlotBuildingDefenseModuleSlotsRules
{

	public static bool CheckMoveFromDefenseBlockSlotToInventory(IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel, IItemActionModel itemActionModel, IPlotBuildingDefenseBlockModuleAdapter<TModuleDescription> adapter, out InventoryItemDescription inventoryItem, out bool isSet) { }

	public static bool CheckMoveFromInventoryToDefenseBlockSlot(int defenseBlockPrivateModelEntityId, IItemActionModel itemActionModel, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel, IPlotBuildingDefenseBlockModuleAdapter<TModuleDescription> adapter, out InventoryItemDescription inventoryItem, out bool isUnset, out bool alreadyContainsSameTypeModule) { }

	public static bool CheckSwapDefenseModuleSlots(IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> firstSlotModel, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> secondSlotModel) { }

	public static bool CheckSwapInventoryWithDefenseBlockSlot(int defenseBlockPrivateModelEntityId, IItemActionModel itemActionModel, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel, IPlotBuildingDefenseBlockModuleAdapter<TModuleDescription> adapter, out InventoryItemDescription inventoryItem, out bool alreadyContainsSameTypeModule) { }

	public static bool CheckUnsetDefenseModuleSlot(IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel) { }

}

