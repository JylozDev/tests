namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"positionModel", "entityGridModel"})]
public class UpdateEntityGridModelSystem : System<ValueTuple`2<IPositionModel, EntityGridModel>>
{
	private readonly IRegularGrid _grid; //Field offset: 0x38
	private readonly WorldTickData _worldTickData; //Field offset: 0x40

	public UpdateEntityGridModelSystem(IRegularGrid grid, WorldTickData worldTickData) { }

	protected virtual void Tick(ITick tick) { }

}

