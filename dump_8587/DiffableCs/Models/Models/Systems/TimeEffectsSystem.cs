namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"effectsModel", "stateModel", "healthModel"})]
public class TimeEffectsSystem : System<ValueTuple`3<ITimeEffectsModel, IBattleCharacterStateModel, HealthModel>>
{

	public TimeEffectsSystem() { }

	protected virtual void Tick(ITick tick) { }

}

