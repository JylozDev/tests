namespace Game.Battle.Entities.Loot.Updaters;

public class LootPositionViewUpdater : UpdaterPoolItem, IUpdater
{
	private const float _eps = 0,001; //Field offset: 0x0
	private const int _seedShift = 25; //Field offset: 0x0
	private IPositionModel _positionModel; //Field offset: 0x20
	private LootEntityView _view; //Field offset: 0x28
	private uint _lootEntityId; //Field offset: 0x30
	private Random _random; //Field offset: 0x34
	private Vector3 _position; //Field offset: 0x38

	public LootPositionViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootPositionViewUpdater Init(LootEntityModel lootEntityModel, LootEntityView view) { }

	protected virtual void OnUpdate() { }

}

