namespace Models.Models.PlotBuildingDefenseBlockModuleAdapter;

public class PlotBuildingDefenseBlockSpecialModuleAdapter : IPlotBuildingDefenseBlockModuleAdapter<DefenseBlockSpecialModuleDescription>
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10

	public PlotBuildingDefenseBlockSpecialModuleAdapter(WorldEntitiesModel worldEntitiesModel) { }

	public override bool CheckSetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slotModel, InventoryItemDescription item, out bool alreadyContainsSameTypeModule) { }

	private bool ContainsSameTypeModules(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> ignoreSlotModel, DefenseBlockSpecialModuleTypeDescription type) { }

	public override bool IsSameItems(IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> firstSlotModel, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> secondSlotModel) { }

	public override void SetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slotModel, InventoryItemDescription item) { }

	public override bool TryGetItem(IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slotModel, out InventoryItemDescription item) { }

	public override bool TryGetSlotModel(int defenseBlockPrivateModelEntityId, DefenseBlockModuleSlotDescription slot, out IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription>& slotModel) { }

	public override void UnsetItem(int defenseBlockPrivateModelEntityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slotModel) { }

}

