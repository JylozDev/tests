namespace ClientCore.Builder;

public class PlotGarageSlotsUpdater : IClientUpdater
{
	private readonly IDataModel _dataModel; //Field offset: 0x10
	private readonly List<IClientUpdater> _updater; //Field offset: 0x18
	private long _dataTickIndex; //Field offset: 0x20

	public PlotGarageSlotsUpdater(PlotModel plotModel, WorldEntitiesModel worldEntitiesModel, IDataModel dataModel) { }

	public override void Update() { }

}

