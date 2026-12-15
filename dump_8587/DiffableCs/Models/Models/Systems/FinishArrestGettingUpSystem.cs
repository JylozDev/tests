namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"validationModel", "arrestTargetModel"})]
public class FinishArrestGettingUpSystem : System<ValueTuple`2<CharacterValidationModel, ArrestTargetModel>>
{

	public FinishArrestGettingUpSystem() { }

	protected virtual void Tick(ITick tick) { }

}

