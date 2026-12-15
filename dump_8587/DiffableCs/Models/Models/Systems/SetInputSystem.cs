namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"inputs", "input", "lastInput"})]
public class SetInputSystem : System<ValueTuple`3<InputsModel, InputModel, InputModel>>
{

	public SetInputSystem() { }

	protected virtual void Tick(ITick tick) { }

}

