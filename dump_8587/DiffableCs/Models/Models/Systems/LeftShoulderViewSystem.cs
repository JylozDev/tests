namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"leftShoulderViewRequest", "isLeftShoulderView"})]
public class LeftShoulderViewSystem : System<ValueTuple`2<RequestModel`1<LeftShoulderViewInputDescription>, IPrimitiveModel`1<Boolean>>>
{

	public LeftShoulderViewSystem() { }

	protected virtual void Tick(ITick tick) { }

}

