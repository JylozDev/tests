namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"characterController", "sprint", "transform", "lookDirection"})]
public class AdaptMoveInputToSprintSystem : System<ValueTuple`4<CharacterControllerModel, SprintModel, ITransformModel, LookDirectionModel>>
{

	public AdaptMoveInputToSprintSystem() { }

	private static Vector2 RotateYawVectorTowardsMoveInput(Vector2 current, Vector2 target, PhysicsCharacterConfig config) { }

	protected virtual void Tick(ITick tick) { }

}

