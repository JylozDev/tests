namespace Models.Models.PlotVehicleSlotCollidersModel;

public class PlotVehicleSlotCollidersModel : IPlotVehicleSlotCollidersModel
{
	private readonly DescriptionModel<LocationVehicleSlotDescription`1<TPlotVehicleSlotDescription>> _descriptionModel; //Field offset: 0x0
	private readonly IPrimitiveData<TVehicleDescription> _data; //Field offset: 0x0
	private readonly IPlotVehicleModelAdapter<TVehicleDescription> _adapter; //Field offset: 0x0
	private readonly IPlotVehicleTransformModel _transformModel; //Field offset: 0x0
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x0
	private readonly HashSet<PhysicsBodyId> _bodyIdsSet; //Field offset: 0x0

	public override HashSet<PhysicsBodyId> Bodies
	{
		 get { } //Length: 5
	}

	public PlotVehicleSlotCollidersModel`2(DescriptionModel<LocationVehicleSlotDescription`1<TPlotVehicleSlotDescription>> descriptionModel, IPrimitiveData<TVehicleDescription> data, IPlotVehicleModelAdapter<TVehicleDescription> adapter, IPlotVehicleTransformModel transformModel) { }

	public override void Destroy(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	public override HashSet<PhysicsBodyId> get_Bodies() { }

	public override void Initialize(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

