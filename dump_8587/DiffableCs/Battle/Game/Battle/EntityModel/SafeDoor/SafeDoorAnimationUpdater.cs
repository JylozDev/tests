namespace Game.Battle.EntityModel.SafeDoor;

public class SafeDoorAnimationUpdater : IStoppedUpdater
{
	private const float _toSeconds = 0,001; //Field offset: 0x0
	private readonly Dictionary<Int32, KinematicObjectsControllerModel> _kinematicObjectsControllers; //Field offset: 0x10
	private readonly SafeDoorModel _safeDoorModel; //Field offset: 0x18
	private readonly SafeDoorView _view; //Field offset: 0x20
	private bool _isUnlocked; //Field offset: 0x28

	public SafeDoorAnimationUpdater(Dictionary<Int32, KinematicObjectsControllerModel> kinematicObjectsControllers, SafeDoorModel safeDoorModel, SafeDoorView view, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

}

