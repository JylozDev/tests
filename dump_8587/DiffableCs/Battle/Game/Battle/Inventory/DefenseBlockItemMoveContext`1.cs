namespace Game.Battle.Inventory;

public abstract class DefenseBlockItemMoveContext : BuilderItemMoveContext
{
	public readonly IPlotBuildingDefenseBlockModuleSlotModel<T> Slot; //Field offset: 0x0

	public DefenseBlockModuleSlotDescription SlotDescription
	{
		 get { } //Length: 70
	}

	protected DefenseBlockItemMoveContext`1(BuilderSlotModel slotModel, IPlotBuildingDefenseBlockModuleSlotModel<T> slot) { }

	public DefenseBlockModuleSlotDescription get_SlotDescription() { }

}

