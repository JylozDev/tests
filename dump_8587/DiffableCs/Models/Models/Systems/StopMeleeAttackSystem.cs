namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"meleeAttackModel", "validationModel"})]
public class StopMeleeAttackSystem : System<ValueTuple`2<MeleeAttackModel, CharacterValidationModel>>
{

	public StopMeleeAttackSystem() { }

	protected virtual void Tick(ITick tick) { }

}

