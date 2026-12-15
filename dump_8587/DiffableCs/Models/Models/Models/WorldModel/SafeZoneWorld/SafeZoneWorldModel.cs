namespace Models.Models.WorldModel.SafeZoneWorld;

public class SafeZoneWorldModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__20_0; //Field offset: 0x8
		public static Func<Int32, Boolean> <>9__22_0; //Field offset: 0x10
		public static Func<Int32, Boolean> <>9__22_1; //Field offset: 0x18
		public static Func<Int32, Boolean> <>9__25_0; //Field offset: 0x20
		public static Func<Int32, Boolean> <>9__26_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <FindFreeSafeZoneWarpPoint>b__25_0(int type) { }

		internal bool <FindObstacleForBattleCharacter>b__22_0(int _) { }

		internal bool <FindObstacleForBattleCharacter>b__22_1(int _) { }

		internal bool <FindSafeZonePivotPositionForHideObjectLeaveCharacter>b__20_0(int _) { }

		internal bool <IsSafeZoneFromVehiclesByBoundingBox>b__26_0(int _) { }

	}

	private const float _verticalWarpRaycastLength = 2,5; //Field offset: 0x0
	private const float _warpPointsAroundObstacleMaxCosToUnitY = 0,7; //Field offset: 0x0
	private const float _warpPointsSearchGroundRaycastLength = 5; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x20
	private readonly SphereCastModel _sphereCastModel; //Field offset: 0x28
	private readonly RaycastModel _raycastModel; //Field offset: 0x30
	private readonly List<PhysicsBodyId> _dynamicQueryResult; //Field offset: 0x38
	private readonly List<PhysicsBodyId> _dynamicQueryObstaclesResult; //Field offset: 0x40
	private readonly List<PhysicsBodyId> _staticQueryResult; //Field offset: 0x48
	private readonly List<PhysicsBodyId> _staticQueryObstaclesResult; //Field offset: 0x50
	private readonly List<PhysicsBodyId> _waterZonesQueryResult; //Field offset: 0x58
	private readonly SafeZoneWarpPointData[] _warpPointsData; //Field offset: 0x60
	private readonly Single[] _centerOfMassTransformMatrixData; //Field offset: 0x68
	private readonly Single[] _pivotTransformMatrixData; //Field offset: 0x70
	private readonly SafeZoneKnockedDownObstacleData _safeZoneKnockedDownObstacleData; //Field offset: 0x78

	public SafeZoneWorldModel(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, SphereCastModel sphereCastModel, RaycastModel raycastModel) { }

	private int CalculatePotentialSafeZoneWarpPointsAroundObstacle(SafeZoneKnockedDownObstacleData obstacle, Span<Single> obstacleCenterOfMassTransformMatrix, float halfPointSize, float warpFromPositionX, float warpFromPositionY, float warpFromPositionZ, float supportPointX, float supportPointY, float supportPointZ, SafeZoneWarpPointData[] warpPointsData) { }

	private int CalculatePotentialSafeZoneWarpPointsForLeaveVehicle(IReadOnlyDictionary<VehicleSeatSlotDescription, VehicleSeatDescription> seats, VehicleSeatSlotDescription mostPrioritySeatSlot, Span<Single> vehiclePivotTransformMatrix, float verticalLocalCenterFromGroundInRestRelativeToPivot, in Vector3 boundingBoxPosition, in Vector3 boundingBoxSize, float halfPointSize, SafeZoneWarpPointData[] warpPointsData, int flags) { }

	private int FindFreeSafeZoneWarpPoint(int warpPointsCount, SafeZoneWarpPointData[] warpPointsData, float halfPointSize, in Vector3 supportPoint, HashSet<PhysicsBodyId> ignoreBodyIds, PhysicsCharacterConfig physicsCharacter, bool useWaterCorrection) { }

	private bool FindObstacleForBattleCharacter(PhysicsBodyId ignoreBodyId, float capsulePositionX, float capsulePositionY, float capsulePositionZ, float capsuleLength, float capsuleRadius, SafeZoneKnockedDownObstacleData obstacle, bool includeDynamicObstacles, bool includeStaticObstacles) { }

	public Vector3 FindSafeZoneBodyPositionForVehicleLeaveCharacter(PhysicsCharacterConfig physicsCharacter, ITransformModel transform, InVehicleModel inVehicleModel, int flags) { }

	public Vector3 FindSafeZonePivotPositionForHideObjectLeaveCharacter(PhysicsBodyId bodyId, PhysicsCharacterConfig physicsCharacter, LocationHideObjectDescription hideObject, Span<Single> hideObjectTransformMatrix) { }

	public Vector3 FindSafeZonePivotPositionForKnockedDownCharacter(PhysicsBodyId bodyId, ITransformModel transform, PhysicsCharacterConfig physicsCharacter, bool canUseVerticalWarp) { }

	public Vector3 FindSafeZonePivotPositionForResetBuildingCharacter(PhysicsCharacterConfig physicsCharacter, LocationBuildingDescription locationBuildingDescription) { }

	public bool IsSafeZoneFromVehiclesByBoundingBox(in Vector3 boundingBoxPosition, in Quaternion boundingBoxOrientation, in Vector3 boundingBoxSize, PhysicsBodyId ignoreBodyId) { }

}

