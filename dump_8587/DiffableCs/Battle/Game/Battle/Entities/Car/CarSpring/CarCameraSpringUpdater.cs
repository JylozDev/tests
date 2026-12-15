namespace Game.Battle.Entities.Car.CarSpring;

public class CarCameraSpringUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly IVehiclesCollisionsModel _vehiclesCollisionsModel; //Field offset: 0x18
	private readonly CarLandingCameraShakeModel _carLandingCameraShakeModel; //Field offset: 0x20
	private readonly PlayerEntityModel _playerEntityModel; //Field offset: 0x28
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x30
	private readonly Transform _springTarget; //Field offset: 0x38
	private readonly Transform _target; //Field offset: 0x40
	private Vector3 _inertia; //Field offset: 0x48
	private CarCameraSettings _cameraSettings; //Field offset: 0x58
	private Nullable<Vector3> _lastVelocity; //Field offset: 0x60
	private bool _isCarOnGround; //Field offset: 0x70
	private float _lastSpeed; //Field offset: 0x74

	public CarCameraSpringUpdater(Transform springTarget, Transform target, IBattleEntitiesModel battleEntitiesModel, IVehiclesCollisionsModel vehiclesCollisionsModel, CarLandingCameraShakeModel carLandingCameraShakeModel, PlayerEntityModel playerEntityModel, BattleScreenView battleScreenView, CarViewDescriptions carViewDescriptions) { }

	private Vector3 GetDeltaInertia() { }

	private bool TryGetCollisionNormal(CarEntityModel carEntityModel, out Vector3 collisionNormal) { }

	public override void Update() { }

	private void UpdateInertia() { }

}

