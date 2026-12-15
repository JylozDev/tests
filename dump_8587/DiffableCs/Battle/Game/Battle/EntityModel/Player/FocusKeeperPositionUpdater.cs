namespace Game.Battle.EntityModel.Player;

public class FocusKeeperPositionUpdater : IUpdater
{
	private const float _maxDistance = 100; //Field offset: 0x0
	private const float _minimalFocusRange = 4,5; //Field offset: 0x0
	private const float _minFocusRangeSqr = 20,25; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly CinemachineBrain _cinemachineBrain; //Field offset: 0x18
	private readonly Transform _cinemachineTransform; //Field offset: 0x20
	private readonly int _layerCollision; //Field offset: 0x28
	private readonly CinemachineVirtualCamera _armedCamera; //Field offset: 0x30
	private readonly CinemachineAimingCameraFollow _aimingCameraFollow; //Field offset: 0x38
	private readonly PlayerRotationInputModel _rotationInputModel; //Field offset: 0x40
	private readonly MixingCameraBlendModel _mixingCameraBlendModel; //Field offset: 0x48
	private float _oldBlendWeight; //Field offset: 0x50
	private float _oldBlendWeight2; //Field offset: 0x54

	public FocusKeeperPositionUpdater(CinemachineBrain cinemachineBrain, CinemachineVirtualCamera armedCamera, BattleModel battleModel) { }

	private float AngleCameraTargetShoulder(float blendWeight, float blendWeight2, float followToTargetMagnitude) { }

	private float Cross(Vector2 a, Vector2 b) { }

	private static float Pitch(Vector2 origin, float hand, Vector2 target) { }

	public override void Update() { }

	private static Vector2 VectorXZ(Vector3 vector) { }

	private static Vector2 VectorYZ(Vector3 vector) { }

}

