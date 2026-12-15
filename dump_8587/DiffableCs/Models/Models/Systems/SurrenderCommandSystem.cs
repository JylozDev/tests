namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"eventModel", "surrenderCommandModel", "copCryBuffEndTs"})]
public class SurrenderCommandSystem : System<ValueTuple`3<IEventModel, SurrenderCommandModel, IPrimitiveModel`1<Int64>>>
{

	public SurrenderCommandSystem() { }

	protected virtual void Tick(ITick tick) { }

}

