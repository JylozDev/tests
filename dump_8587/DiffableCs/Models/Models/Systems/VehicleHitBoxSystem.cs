namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"accessModel", "hitBoxIdModel", "bodyId", "transform", "hitBoxDescription"})]
public class VehicleHitBoxSystem : System<ValueTuple`5<IHitBoxAccessModel, HitBoxIdModel, PhysicsBodyId, VehicleTransformModel, TransformHitBoxDescription>>
{
	private readonly HitBoxesModel _hitBoxes; //Field offset: 0x38

	public VehicleHitBoxSystem(HitBoxesModel hitBoxes) { }

	protected virtual void Tick(ITick tick) { }

}

