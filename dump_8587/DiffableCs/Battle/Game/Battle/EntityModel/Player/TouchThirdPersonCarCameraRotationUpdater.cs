namespace Game.Battle.EntityModel.Player;

public class TouchThirdPersonCarCameraRotationUpdater : IUpdater
{
	private readonly BattleCharacterEntityView _battleCharacterEntityView; //Field offset: 0x10
	private readonly LookView _lookView; //Field offset: 0x18
	private readonly PlayerCameraViewDescriptions _playerCameraViewDescriptions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly PlayerRotationInputModel _rotationInputModel; //Field offset: 0x30
	private readonly PlayerMovementInputModel _movementInputModel; //Field offset: 0x38
	private readonly PlayerInVehicleModel _playerInVehicleModel; //Field offset: 0x40
	private float _delayTimer; //Field offset: 0x48
	private Quaternion _cachedRotation; //Field offset: 0x4C
	private CarEntityModel _cachedCarEntityModel; //Field offset: 0x60

	private CarDriveInputModel CarInputModel
	{
		private get { } //Length: 551
	}

	public TouchThirdPersonCarCameraRotationUpdater(BattleCharacterEntityView battleCharacterEntityView, LookView lookView, PlayerRotationInputModel rotationInputModel, PlayerMovementInputModel movementInputModel, PlayerCameraViewDescriptions playerCameraViewDescriptions, PlayerInVehicleModel playerInVehicleModel, IBattleEntitiesModel battleEntitiesModel) { }

	private CarDriveInputModel get_CarInputModel() { }

	private void Reset() { }

	private void SetRotation(float targetAngleY) { }

	public override void Update() { }

}

