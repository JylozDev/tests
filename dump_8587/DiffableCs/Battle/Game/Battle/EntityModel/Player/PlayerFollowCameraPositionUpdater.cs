namespace Game.Battle.EntityModel.Player;

public class PlayerFollowCameraPositionUpdater : IUpdater
{
	private readonly Transform _cameraFollow; //Field offset: 0x10
	private readonly PlayerCameraModel _cameraModel; //Field offset: 0x18
	private readonly IBattleCharacterStateModel _state; //Field offset: 0x20
	private BattleCharacterState _oldState; //Field offset: 0x28
	private Vector3 _oldPosition; //Field offset: 0x2C

	public PlayerFollowCameraPositionUpdater(Transform cameraFollow, PlayerCameraModel cameraModel, IBattleCharacterStateModel state) { }

	public override void Update() { }

}

