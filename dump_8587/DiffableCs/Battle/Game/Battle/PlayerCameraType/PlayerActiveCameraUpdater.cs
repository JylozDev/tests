namespace Game.Battle.PlayerCameraType;

public class PlayerActiveCameraUpdater : IUpdater
{
	private const float MinVelocityLen = 0,06; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntities; //Field offset: 0x10
	private readonly MixingCameraBlendModel _blendModel; //Field offset: 0x18
	private readonly CinemachineVirtualCamera _armed; //Field offset: 0x20
	private readonly CinemachineVirtualCamera _helicopter; //Field offset: 0x28
	private readonly CinemachineVirtualCamera _emotion; //Field offset: 0x30
	private readonly CinemachineVirtualCamera _hiding; //Field offset: 0x38
	private readonly CinemachineVirtualCamera _sprint; //Field offset: 0x40
	private readonly CinemachineVirtualCamera _closeToGround; //Field offset: 0x48
	private readonly CinemachineVirtualCamera _knockout; //Field offset: 0x50
	private readonly CinemachineVirtualCamera _water; //Field offset: 0x58
	private readonly CarCameraView _carCamera; //Field offset: 0x60
	private readonly BattleCharacterModel _player; //Field offset: 0x68
	private readonly CharacterVelocityModel _velocity; //Field offset: 0x70
	private readonly SelectedItemModel _selectedItemModel; //Field offset: 0x78
	private readonly UsableItemViewDescriptions _usableItemViewDescriptions; //Field offset: 0x80
	private readonly ThrowableItemViewDescriptions _throwableItemViewDescriptions; //Field offset: 0x88
	private readonly PlayerCameraTypeModel _playerCameraTypeModel; //Field offset: 0x90
	private bool _isSprinting; //Field offset: 0x98

	public PlayerActiveCameraUpdater(IBattleEntitiesModel battleEntities, PlayerEntityModel player, BattleModel battleModel, BattleScreenView battleView, BattleScreenContent content) { }

	private CinemachineVirtualCameraBase GetTargetCamera(CameraType targetCameraType) { }

	private CameraType GetTargetCameraType() { }

	public override void Update() { }

}

