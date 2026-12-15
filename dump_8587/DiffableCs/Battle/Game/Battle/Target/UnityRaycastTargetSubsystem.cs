namespace Game.Battle.Target;

public class UnityRaycastTargetSubsystem : TargetSubsystem<UnityRaycastTargetObject>
{
	private readonly float _maxDistance; //Field offset: 0x38
	private readonly float _upOffset; //Field offset: 0x3C
	private readonly int _layerMask; //Field offset: 0x40
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x48
	private readonly UnityCastTargetSubsystemChecker _checker; //Field offset: 0x50
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x58
	private readonly UnityRaycastResultModel _model; //Field offset: 0x60
	private readonly Dictionary<Collider, UnityRaycastTargetObject> _targetObjectsByColliders; //Field offset: 0x68

	public UnityRaycastTargetSubsystem(IBattleEntitiesModel battleEntitiesModel, UnityCastTargetSubsystemChecker checker, TargetModel targetModel, BattleCameraModel cameraModel, UnityRaycastResultModel model) { }

	protected virtual void OnAdd(UnityRaycastTargetObject targetObject) { }

	protected virtual void OnAddProvider(ITargetProvider targetProvider, string debugId) { }

	protected virtual void OnRemove(UnityRaycastTargetObject targetObject) { }

	protected virtual void OnRemoveProvider(ITargetProvider targetProvider) { }

	protected virtual bool TryFindTarget(out ITargetObject targetObject, out ITargetProvider targetProvider, out float distance) { }

}

