namespace Game.Battle.Inputs;

public class AutomaticShotInputUpdater : IStoppedUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly TimeModel _timeModel; //Field offset: 0x18
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x20
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x28
	private readonly ShotIntentionModel _shotIntentionModel; //Field offset: 0x30
	private readonly ShotParamsModel _shotParamsModel; //Field offset: 0x38
	private long _playerNowTs; //Field offset: 0x40
	private long _currentTickStartTs; //Field offset: 0x48
	private long _previousTickStartTs; //Field offset: 0x50
	private Vector3 _currentLookDirection; //Field offset: 0x58
	private Vector3 _currentTickStartLookDirection; //Field offset: 0x64
	private Vector3 _previousTickStartLookDirection; //Field offset: 0x70

	public AutomaticShotInputUpdater(BattleModel battle) { }

	private bool CanFollowPreviousShot(long shotEndTs) { }

	private void SetInput() { }

	private void SetShotParams() { }

	public override void Stop() { }

	public override void Update() { }

	private void UpdateRuntimeData() { }

}

