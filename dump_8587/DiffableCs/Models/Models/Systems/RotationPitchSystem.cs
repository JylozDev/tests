namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"lookDirectionModel", "battleCharacterSkeletonDeformationDescription", "transformModel", "replicatedTransformModel", "stateModel", "knockdownModel"})]
public class RotationPitchSystem : System<ValueTuple`6<LookDirectionModel, BattleCharacterSkeletonDeformationConfig, ITransformModel, CharacterReplicatedTransformModel, IBattleCharacterStateModel, KnockdownModel>>
{

	public RotationPitchSystem() { }

	protected virtual void Tick(ITick tick) { }

}

