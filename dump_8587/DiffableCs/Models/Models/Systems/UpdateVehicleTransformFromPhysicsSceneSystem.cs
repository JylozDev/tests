namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "bodyId", "transform"})]
public class UpdateVehicleTransformFromPhysicsSceneSystem : System<ValueTuple`3<Int32, PhysicsBodyId, VehicleTransformModel>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly WorldTickData _worldTickData; //Field offset: 0x40
	private readonly float _eps; //Field offset: 0x48

	public UpdateVehicleTransformFromPhysicsSceneSystem(PhysicsSceneModel physicsSceneModel, WorldTickData worldTickData, float eps) { }

	protected virtual void Tick(ITick tick) { }

}

