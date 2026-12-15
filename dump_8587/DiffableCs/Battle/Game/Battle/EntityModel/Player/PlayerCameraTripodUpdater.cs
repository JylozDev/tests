namespace Game.Battle.EntityModel.Player;

public class PlayerCameraTripodUpdater : IUpdater
{
	private readonly CharacterCrouchModel _crouchModel; //Field offset: 0x10
	private readonly PlayerCameraModel _playerCameraModel; //Field offset: 0x18
	private readonly IPrimitiveModel<Boolean> _isLeftShoulderView; //Field offset: 0x20
	private readonly BattleCharacterConfig _config; //Field offset: 0x28
	private readonly Cinemachine3rdPersonFollow[] _cameraFollows; //Field offset: 0x30

	public PlayerCameraTripodUpdater(CharacterCrouchModel crouchModel, PlayerCameraModel playerCameraModel, IPrimitiveModel<Boolean> isLeftShoulderView, BattleCharacterConfig config, Cinemachine3rdPersonFollow[] cameraFollows) { }

	public override void Update() { }

}

