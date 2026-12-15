namespace Game.Battle.Entities.BattleCharacter.Shoot;

public class PlayerFireModelUpdater : IUpdater
{
	private readonly TimeModel _timeModel; //Field offset: 0x10
	private readonly ShotIntentionModel _shotIntentionModel; //Field offset: 0x18
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x20
	private readonly PlayerClientModel _clientModel; //Field offset: 0x28
	private bool _isClientFiring; //Field offset: 0x30
	private bool _isServerFiring; //Field offset: 0x31
	private bool _isPredictivelyStopped; //Field offset: 0x32
	private long _startFiringTs; //Field offset: 0x38
	private long _currentShotIndexEndTs; //Field offset: 0x40
	private long _predictivelyStoppedShotEndTs; //Field offset: 0x48
	private int _shotIndex; //Field offset: 0x50

	public PlayerFireModelUpdater(TimeModel timeModel, ShotIntentionModel shotIntentionModel, BattleCharacterModel serverModel, PlayerClientModel clientModel) { }

	private void PredictFiringStop() { }

	private void SetStopPrediction(bool isStopped, long shotEndTs = 0) { }

	public override void Update() { }

	private void UpdateClientFireModel() { }

	private void UpdateFiringStates() { }

}

