namespace Models.Models.PlotBuildingDefenseBlockModuleSlotsModel;

[DefaultMember("Item")]
public class PlotBuildingDefenseBlockModuleSlotsModel : IPlotBuildingDefenseBlockModuleSlotsModel<T>, IEnumerable<IPlotBuildingDefenseBlockModuleSlotModel`1<T>>, IEnumerable
{
	private readonly Dictionary<DefenseBlockModuleSlotDescription, IPlotBuildingDefenseBlockModuleSlotModel`1<T>> _slots; //Field offset: 0x0

	public override IPlotBuildingDefenseBlockModuleSlotModel<T> Item
	{
		 get { } //Length: 42
	}

	public PlotBuildingDefenseBlockModuleSlotsModel`1(ReadOnlyEnum<DefenseBlockModuleSlotDescription> slotDescriptions, int slotsCount, DefenseBlockModuleSlotsData<T> data) { }

	public override void Clear() { }

	public override IPlotBuildingDefenseBlockModuleSlotModel<T> get_Item(DefenseBlockModuleSlotDescription description) { }

	public override IEnumerator<IPlotBuildingDefenseBlockModuleSlotModel`1<T>> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGet(DefenseBlockModuleSlotDescription description, out IPlotBuildingDefenseBlockModuleSlotModel<T>& model) { }

}

