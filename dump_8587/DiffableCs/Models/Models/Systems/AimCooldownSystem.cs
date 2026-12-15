namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"groundedEvent", "aimStateModel"})]
public class AimCooldownSystem : System<ValueTuple`2<IEventModel, AimStateModel>>
{

	public AimCooldownSystem() { }

	protected virtual void Tick(ITick tick) { }

}

