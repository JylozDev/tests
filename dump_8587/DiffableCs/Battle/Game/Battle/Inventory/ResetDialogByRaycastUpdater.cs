namespace Game.Battle.Inventory;

public class ResetDialogByRaycastUpdater : UpdaterPoolItem, IUpdater
{
	private BattleCharacterModel _characterModel; //Field offset: 0x20
	private IScreenModel _screenModel; //Field offset: 0x28
	private InteractRaycastModel _interactRaycastModel; //Field offset: 0x30
	private int _entityId; //Field offset: 0x38
	private WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x40
	private INow _now; //Field offset: 0x48

	public ResetDialogByRaycastUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ResetDialogByRaycastUpdater Init(BattleCharacterModel characterModel, IScreenModel screenModel, InteractRaycastModel interactRaycastModel, int entityId, WorldEntitiesModel worldEntitiesModel, INow now) { }

	protected virtual void OnUpdate() { }

}

