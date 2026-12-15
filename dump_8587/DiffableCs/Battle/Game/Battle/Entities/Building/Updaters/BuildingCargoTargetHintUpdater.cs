namespace Game.Battle.Entities.Building.Updaters;

public class BuildingCargoTargetHintUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x20
	private IBuildingCargoModel _cargoModel; //Field offset: 0x28
	private ITargetObject _targetObject; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38

	public BuildingCargoTargetHintUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuildingCargoTargetHintUpdater Init(TargetHintObjectsModel targetHintObjectsModel, IBuildingCargoModel cargoModel, ITargetObject targetObject) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateVisible(bool isVisible) { }

}

