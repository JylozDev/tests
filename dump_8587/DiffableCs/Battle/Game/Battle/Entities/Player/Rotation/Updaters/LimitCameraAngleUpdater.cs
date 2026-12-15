namespace Game.Battle.Entities.Player.Rotation.Updaters;

public class LimitCameraAngleUpdater : IUpdater
{
	private const float _dampTime = 1; //Field offset: 0x0
	private const float _dampTimeOnVehicleBound = 0,3; //Field offset: 0x0
	private readonly PlayerRotationInputModel _rotationInputModel; //Field offset: 0x10
	private readonly InVehicleModel _playerInVehicleModel; //Field offset: 0x18
	private readonly HelicopterViewDescriptions _helicopterViewDescriptions; //Field offset: 0x20
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly Cinemachine3rdPersonFollow _cameraFollow; //Field offset: 0x38

	public LimitCameraAngleUpdater(PlayerRotationInputModel rotationInputModel, InVehicleModel playerInVehicleModel, HelicopterViewDescriptions helicopterViewDescriptions, CarViewDescriptions carViewDescriptions, IBattleEntitiesModel battleEntitiesModel, CarCameraView carCamera) { }

	private void GetThresholds(out float topThreshold, out float bottomThreshold, out float dampTime) { }

	public override void Update() { }

}

