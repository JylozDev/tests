namespace Models.Models.PlotBuildingDefenseBlockModuleAdapter;

public interface IPlotBuildingDefenseBlockModuleAdapter
{

	public bool CheckSetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel, InventoryItemDescription item, out bool alreadyContainsSameTypeModule) { }

	public bool IsSameItems(IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> firstSlotModel, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> secondSlotModel) { }

	public void SetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel, InventoryItemDescription item) { }

	public bool TryGetItem(IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel, out InventoryItemDescription item) { }

	public bool TryGetSlotModel(int defenseBlockPrivateModelEntityId, DefenseBlockModuleSlotDescription slot, out IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription>& slotModel) { }

	public void UnsetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<TModuleDescription> slotModel) { }

}

