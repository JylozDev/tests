namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"battleCharacterDescription", "moveInputModel", "moveDirectionInput", "transform"})]
public class MoveDirectionSystem : System<ValueTuple`4<BattleCharacterConfig, VectorInputModel, IMoveDirectionModel, ITransformModel>>
{
	private const float _eps = 0,01; //Field offset: 0x0

	public MoveDirectionSystem() { }

	protected virtual void Tick(ITick tick) { }

}

