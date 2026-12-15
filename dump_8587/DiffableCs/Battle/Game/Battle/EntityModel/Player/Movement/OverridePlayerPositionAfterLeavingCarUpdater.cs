namespace Game.Battle.EntityModel.Player.Movement;

public class OverridePlayerPositionAfterLeavingCarUpdater : IUpdater
{
	private enum Stage : int
	{
		None = 0,
		Warp = 1,
		Reinterpolate = 2,
	}

	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x10
	private readonly SetMovementModel _setMovement; //Field offset: 0x18
	private readonly ITransformModel _transform; //Field offset: 0x20
	private readonly TimeModel _timeModel; //Field offset: 0x28
	private long _tickStartTs; //Field offset: 0x30
	private bool _next; //Field offset: 0x38
	private Stage _stage; //Field offset: 0x3C
	private BattleCharacterState _oldState; //Field offset: 0x40
	private MovementData _p1; //Field offset: 0x48
	private MovementData _p2; //Field offset: 0x70

	public OverridePlayerPositionAfterLeavingCarUpdater(IBattleCharacterStateModel stateModel, SetMovementModel setMovement, ITransformModel transform, TimeModel timeModel) { }

	public override void Update() { }

	private void UpdatePosition() { }

	private void UpdateStage() { }

}

