namespace Game.Battle.HideObject;

public class HideObjectCameraUpdater : IUpdater
{
	private readonly CinemachineVirtualCamera _hideCamera; //Field offset: 0x10
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x18
	private readonly PlayerRotationInputModel _rotationInputModel; //Field offset: 0x20
	private readonly LocationDescription _location; //Field offset: 0x28
	private readonly Dictionary<Int32, HideObjectView> _locationHideObjects; //Field offset: 0x30
	private LocationHideObjectDescription _lastHideObject; //Field offset: 0x38

	public HideObjectCameraUpdater(LocationScreenViewModel locationScreenViewModel, CinemachineVirtualCamera hideCamera, BattleCharacterModel serverModel, PlayerRotationInputModel rotationInputModel, LocationDescription location) { }

	public override void Update() { }

}

