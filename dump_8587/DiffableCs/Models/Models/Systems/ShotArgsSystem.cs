namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"shotEvent", "lookDirectionModel", "shotInterpolation", "fire", "random", "shotArgs", "weaponSpreadArgs", "weapon", "bodyId", "crouchModel", "description", "indexRollback", "camera", "aimMode", null, null, null, null, null, null, null})]
public class ShotArgsSystem : System<ValueTuple`8<IEventModel, LookDirectionModel, ShotInterpolationModel, FireModel, RandomModel, ShotArgsModel, WeaponSpreadArgsModel, ValueTuple`7<IWeaponModel, PhysicsBodyId, CrouchModel, BattleCharacterConfig, IPrimitiveModel`1<Int64>, BattleCharacterCameraModel, IPrimitiveModel`1<AimModeDescription>>>>
{
	private static float _eps; //Field offset: 0x0
	private readonly HitBoxesModel _hitBoxesModel; //Field offset: 0x38
	private readonly SnapshotsModel<PhysicsData> _physicsSnapshots; //Field offset: 0x40
	private readonly RaycastModel _raycastModel; //Field offset: 0x48
	private readonly IInterpolatedHitBoxes _interpolatedHitBoxes; //Field offset: 0x50
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x58
	private readonly RaycastResult _raycastResult; //Field offset: 0x60
	private readonly SphereCastModel _sphereCastModel; //Field offset: 0x68

	private static ShotArgsSystem() { }

	public ShotArgsSystem(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, SnapshotsModel<PhysicsData> physicsSnapshots, RaycastModel raycastModel, IInterpolatedHitBoxes interpolatedHitBoxes, SphereCastModel sphereCastModel) { }

	private Vector3 ApplySpreadToShotDirection(RandomModel random, Vector3 lookDirection, float spread, out float spreadX, out float spreadY, out Vector3 spreadBasisX, out Vector3 spreadBasisY) { }

	private HitBoxesData GetHitBoxesData(long simulatedTickIndex, long shotSimulatedTimeOffset, long tickPeriod) { }

	private PhysicsData GetPhysicsData(long tickIndex) { }

	private Vector3 GetShotDirection(PhysicsData physicsData, HitBoxesData hitBoxesData, Vector3 lookDirection, Vector3 cameraPosition, Vector3 shotPosition, PhysicsBodyId bodyId, float range, float blockableRange, float shotStartOffsetFromCamera, out bool isMissCast) { }

	private float RandomizeSpread(float maxSpread, RandomModel random) { }

	private void SpreadDirection(Vector3 spreadBasisZ, out Vector3 spreadBasisX, out Vector3 spreadBasisY) { }

	protected virtual void Tick(ITick tick) { }

}

