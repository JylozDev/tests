namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"lookDirectionInput", "lastLookDirectionModel"})]
public class ClearLookDirectionInputSystem : System<ValueTuple`2<LookDirectionInputModel, LastLookDirectionModel>>
{

	public ClearLookDirectionInputSystem() { }

	protected virtual void Tick(ITick tick) { }

}

