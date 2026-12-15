namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"shotInput", "shotEvent", "fireModel"})]
public class FireSystem : System<ValueTuple`3<IEventModel, IEventModel, FireModel>>
{

	public FireSystem() { }

	private bool CheckShotCooldown(FireModel fireModel, long now) { }

	protected virtual void Tick(ITick tick) { }

}

