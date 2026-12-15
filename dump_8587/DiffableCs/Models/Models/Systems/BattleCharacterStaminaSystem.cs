namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"entityId", "stamina", "staminaDamage", "state"})]
public abstract class BattleCharacterStaminaSystem : System<ValueTuple`4<Int32, BattleCharacterStaminaModel, BattleCharacterStaminaDamageModel, IBattleCharacterStateModel>>
{

	protected BattleCharacterStaminaSystem() { }

	protected abstract void HandleDamage(int entityId, int damage, long now) { }

	protected virtual void Tick(ITick tick) { }

}

