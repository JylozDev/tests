namespace Game.Battle.EntityModel;

public class LootNodeTargetHintUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private ITargetObject _targetObject; //Field offset: 0x20
	private TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x28
	private LootNodeModel _lootNodeModel; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38

	public LootNodeTargetHintUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootNodeTargetHintUpdater Init(ITargetObject targetObject, TargetHintObjectsModel targetHintObjectsModel, LootNodeModel lootNodeModel) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateVisible(bool isVisible) { }

}

