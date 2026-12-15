namespace Game.Battle.Inventory;

public class ResetDialogByDistanceUpdater : UpdaterPoolItem, IUpdater
{
	private IPositionModel _characterPositionModel; //Field offset: 0x20
	private IPositionModel _targetPositionModel; //Field offset: 0x28
	private IScreenModel _screenModel; //Field offset: 0x30
	private float _sqrDistance; //Field offset: 0x38

	public ResetDialogByDistanceUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ResetDialogByDistanceUpdater Init(BattleCharacterModel characterModel, IScreenModel screenModel, Vector3 position, float sqrDistance) { }

	public ResetDialogByDistanceUpdater Init(BattleCharacterModel characterModel, IScreenModel screenModel, IPositionModel positionModel, float sqrDistance) { }

	protected virtual void OnUpdate() { }

}

