namespace Models.Models.PlotBuildingDefenseBlockModuleSlotModel;

public class PlotBuildingDefenseBlockModuleSlotModel : IPlotBuildingDefenseBlockModuleSlotModel<T>
{
	private readonly DefenseBlockModuleSlotDescription _slotDescription; //Field offset: 0x0
	private readonly DefenseBlockModuleSlotsData<T> _slotsData; //Field offset: 0x0

	public override bool IsEmpty
	{
		 get { } //Length: 157
	}

	public override T Item
	{
		 get { } //Length: 286
	}

	public override DefenseBlockModuleSlotDescription SlotDescription
	{
		 get { } //Length: 5
	}

	public PlotBuildingDefenseBlockModuleSlotModel`1(DefenseBlockModuleSlotDescription slotDescription, DefenseBlockModuleSlotsData<T> slotsData) { }

	public override bool get_IsEmpty() { }

	public override T get_Item() { }

	public override DefenseBlockModuleSlotDescription get_SlotDescription() { }

	public override void Set(T item) { }

	public override void Unset() { }

}

