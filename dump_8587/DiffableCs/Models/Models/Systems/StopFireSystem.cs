namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"fireModel", "validationModel"})]
public class StopFireSystem : System<ValueTuple`2<FireModel, CharacterValidationModel>>
{

	public StopFireSystem() { }

	protected virtual void Tick(ITick tick) { }

}

