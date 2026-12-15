namespace Game.Battle.Target;

public class UnityCastTargetSubsystemChecker
{
	private readonly Dictionary<Int32, IInteractEntityModel> _interactEntities; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x20

	public UnityCastTargetSubsystemChecker(Dictionary<Int32, IInteractEntityModel> interactEntities, TimeModel time, InteractRaycastModel interactRaycastModel) { }

	public bool CheckAngle(RaycastHit hit, Vector3 playerPosition, RaycastTargetOptions raycastTargetOptions) { }

	public bool CheckByEntity(BattleCharacterModel model, int entityId, ref TargetCheckerHitResult targetCheckerHitResult) { }

	public bool CheckInteract(BattleCharacterModel model, float upOffset, UnityRaycastTargetOptions targetOptions, RaycastHit hit, out TargetCheckerHitResult targetCheckerHitResult) { }

}

