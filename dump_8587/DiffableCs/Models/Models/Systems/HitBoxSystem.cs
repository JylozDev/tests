namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"accessModel", "hitBoxIdModel", "rigidBodyId", "skeletonModel", "transformModel", "skeletonAnimationModel"})]
public class HitBoxSystem : System<ValueTuple`6<IHitBoxAccessModel, HitBoxIdModel, PhysicsBodyId, SkeletonModel, ITransformModel, SkeletonAnimationModel>>
{
	private readonly HitBoxesModel _hitBoxes; //Field offset: 0x38
	private readonly SkeletonHitBoxConfig _hitBoxDescription; //Field offset: 0x40
	private readonly SkeletonConfig _skeletonDescription; //Field offset: 0x48
	private readonly HitBoxCharactersData _hitBoxCharactersData; //Field offset: 0x50

	public HitBoxSystem(HitBoxesModel hitBoxes, SkeletonHitBoxConfig hitBoxDescription, SkeletonConfig skeletonDescription) { }

	protected virtual void Tick(ITick tick) { }

}

