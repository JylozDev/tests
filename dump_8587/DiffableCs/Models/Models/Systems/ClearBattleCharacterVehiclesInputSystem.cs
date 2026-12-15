namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"carInput", "helicopterInput"})]
public class ClearBattleCharacterVehiclesInputSystem : System<ValueTuple`2<BattleCharacterCarInputModel, BattleCharacterHelicopterInputModel>>
{

	public ClearBattleCharacterVehiclesInputSystem() { }

	protected virtual void Tick(ITick tick) { }

}

