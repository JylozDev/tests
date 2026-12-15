namespace Game.Battle.Entities.Building.Updaters;

public class NpcTargetHintUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x20
	private ITargetObject _targetObject; //Field offset: 0x28
	private BattleNpcModel _npcModel; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38

	public NpcTargetHintUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public NpcTargetHintUpdater Init(TargetHintObjectsModel targetHintObjectsModel, ITargetObject targetObject, BattleNpcModel npcModel) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateVisible(bool isVisible) { }

}

