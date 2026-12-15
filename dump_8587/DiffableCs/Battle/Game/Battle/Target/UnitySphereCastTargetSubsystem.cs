namespace Game.Battle.Target;

public class UnitySphereCastTargetSubsystem : TargetSubsystem<UnitySpherecastTargetObject>
{
	private readonly float _maxDistance; //Field offset: 0x38
	private readonly float _sphereRadius; //Field offset: 0x3C
	private readonly float _cameraOffset; //Field offset: 0x40
	private readonly float _cameraAimingOffset; //Field offset: 0x44
	private readonly float _upOffset; //Field offset: 0x48
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x50
	private readonly int _layerMask; //Field offset: 0x58
	private readonly UnityCastTargetSubsystemChecker _checker; //Field offset: 0x60
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x68
	private readonly UnitySpherecastResultModel _model; //Field offset: 0x70
	private readonly BattleScreenView _battleScreenView; //Field offset: 0x78
	private readonly Dictionary<Collider, UnitySpherecastTargetObject> _targetObjectsByColliders; //Field offset: 0x80

	public UnitySphereCastTargetSubsystem(IBattleEntitiesModel battleEntitiesModel, UnityCastTargetSubsystemChecker checker, TargetModel targetModel, BattleCameraModel cameraModel, UnitySpherecastResultModel model) { }

	private float GetDot(RaycastHit hit, Vector3 rayDirection) { }

	protected virtual void OnAdd(UnitySpherecastTargetObject targetObject) { }

	protected virtual void OnAddProvider(ITargetProvider targetProvider, string debugId) { }

	protected virtual void OnRemove(UnitySpherecastTargetObject targetObject) { }

	protected virtual void OnRemoveProvider(ITargetProvider targetProvider) { }

	protected virtual bool TryFindTarget(out ITargetObject targetObject, out ITargetProvider targetProvider, out float distance) { }

}

