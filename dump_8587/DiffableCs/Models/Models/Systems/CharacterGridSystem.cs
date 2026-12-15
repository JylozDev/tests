namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "positionModel", "battleCharacterStateModel", "entityGridModel"})]
public class CharacterGridSystem : System<ValueTuple`4<Int32, IPositionModel, IBattleCharacterStateModel, EntityGridModel>>
{
	private readonly IRegularGrid _grid; //Field offset: 0x38

	public CharacterGridSystem(IRegularGrid grid) { }

	protected virtual void Tick(ITick tick) { }

}

