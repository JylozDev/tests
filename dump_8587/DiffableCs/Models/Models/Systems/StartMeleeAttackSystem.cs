namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"meleeAttackEvent", "meleeAttackModel"})]
public class StartMeleeAttackSystem : System<ValueTuple`2<IEventModel, MeleeAttackModel>>
{

	public StartMeleeAttackSystem() { }

	protected virtual void Tick(ITick tick) { }

}

