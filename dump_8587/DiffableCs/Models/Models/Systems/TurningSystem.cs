namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"turningModel", "velocityModel", "transformModel", "lookDirectionModel", "battleCharacterSkeletonDeformationDescription", "battleStanceModel", "stateModel", "knockdownModel", null})]
public class TurningSystem : System<ValueTuple`8<TurningModel, CharacterVelocityModel, ITransformModel, LookDirectionModel, BattleCharacterSkeletonDeformationConfig, BattleStanceModel, IBattleCharacterStateModel, ValueTuple`1<KnockdownModel>>>
{
	private const float _eps = 1E-05; //Field offset: 0x0

	public TurningSystem() { }

	protected virtual void Tick(ITick tick) { }

}

