namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"hitBoxIdModel", "hitBoxAccessModel", "warpedEvent"})]
public class PrepareHitBoxIdSystem : System<ValueTuple`3<HitBoxIdModel, IHitBoxAccessModel, IEventModel>>
{

	public PrepareHitBoxIdSystem() { }

	protected virtual void Tick(ITick tick) { }

}

