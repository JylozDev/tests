namespace Models.Models.PlotBuildingDefenseBlockModuleSlotsModel;

[DefaultMember("Item")]
public interface IPlotBuildingDefenseBlockModuleSlotsModel : IEnumerable<IPlotBuildingDefenseBlockModuleSlotModel`1<T>>, IEnumerable
{

	public IPlotBuildingDefenseBlockModuleSlotModel<T> Item
	{
		 get { } //Length: 0
	}

	public void Clear() { }

	public IPlotBuildingDefenseBlockModuleSlotModel<T> get_Item(DefenseBlockModuleSlotDescription description) { }

	public bool TryGet(DefenseBlockModuleSlotDescription description, out IPlotBuildingDefenseBlockModuleSlotModel<T>& model) { }

}

