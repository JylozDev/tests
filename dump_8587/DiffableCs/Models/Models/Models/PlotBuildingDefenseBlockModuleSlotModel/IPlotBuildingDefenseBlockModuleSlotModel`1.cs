namespace Models.Models.PlotBuildingDefenseBlockModuleSlotModel;

public interface IPlotBuildingDefenseBlockModuleSlotModel
{

	public bool IsEmpty
	{
		 get { } //Length: 0
	}

	public T Item
	{
		 get { } //Length: 0
	}

	public DefenseBlockModuleSlotDescription SlotDescription
	{
		 get { } //Length: 0
	}

	public bool get_IsEmpty() { }

	public T get_Item() { }

	public DefenseBlockModuleSlotDescription get_SlotDescription() { }

	public void Set(T item) { }

	public void Unset() { }

}

