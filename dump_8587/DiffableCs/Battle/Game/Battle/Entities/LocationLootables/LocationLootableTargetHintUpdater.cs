namespace Game.Battle.Entities.LocationLootables;

public class LocationLootableTargetHintUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private ITargetObject _targetObject; //Field offset: 0x20
	private TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x28
	private ILootObjectModel _lootObjectModel; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38

	public LocationLootableTargetHintUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public LocationLootableTargetHintUpdater Init(ITargetObject targetObject, TargetHintObjectsModel targetHintObjectsModel, ILootObjectModel lootObjectModel) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateVisible(bool isVisible) { }

}

