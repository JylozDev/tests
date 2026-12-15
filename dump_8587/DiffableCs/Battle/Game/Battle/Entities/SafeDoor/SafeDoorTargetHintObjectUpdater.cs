namespace Game.Battle.Entities.SafeDoor;

public class SafeDoorTargetHintObjectUpdater : IStoppedUpdater
{
	private readonly SafeDoorView _view; //Field offset: 0x10
	private readonly ITargetObject _targetObject; //Field offset: 0x18
	private readonly SafeDoorModel _safeDoorModel; //Field offset: 0x20
	private readonly TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x28
	private readonly Dictionary<Int32, KinematicObjectsControllerModel> _kinematicObjectsControllers; //Field offset: 0x30
	private bool _isHintActive; //Field offset: 0x38

	public SafeDoorTargetHintObjectUpdater(SafeDoorView view, ITargetObject targetObject, BattleModel battleModel, SafeDoorModel safeDoorModel, IRegisterDisposable disposable) { }

	public override void Stop() { }

	public override void Update() { }

	private void UpdateHintActive(bool isHintActive) { }

}

