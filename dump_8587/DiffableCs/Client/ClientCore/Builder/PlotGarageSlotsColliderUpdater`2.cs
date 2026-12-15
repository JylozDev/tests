namespace ClientCore.Builder;

public class PlotGarageSlotsColliderUpdater : IClientUpdater
{
	private readonly IDataModel _dataModel; //Field offset: 0x0
	private readonly List<IClientUpdater> _updater; //Field offset: 0x0
	private long _dataTickIndex; //Field offset: 0x0

	public PlotGarageSlotsColliderUpdater`2(IEnumerable<IPlotVehicleModel`2<TPlotVehicleSlotDescription, TVehicleDescription>> vehicles, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, IDataModel dataModel) { }

	public override void Update() { }

}

