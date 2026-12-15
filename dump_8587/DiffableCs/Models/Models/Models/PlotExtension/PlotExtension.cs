namespace Models.Models.PlotExtension;

public static class PlotExtension
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <FindEntitiesToTeleportOut>b__8_0(int _) { }

	}

	private static readonly List<PhysicsBodyId> _bodyIds; //Field offset: 0x0
	private static readonly List<Int32> _characters; //Field offset: 0x8
	private static readonly List<Int32> _vehicles; //Field offset: 0x10
	private static readonly List<Int32> _gridSearchResult; //Field offset: 0x18
	private static readonly float _searchGroundHeight; //Field offset: 0x20
	private static readonly float _searchGroundRaycastLength; //Field offset: 0x24

	private static PlotExtension() { }

	public static void CalculateAssetsValues(RealmAssetsValuesCounter counter, PlotModel plotModel, WorldEntitiesModel worldEntitiesModel) { }

	public static bool CanEvict(int characterId, PlotModel plotModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	public static BoxColliderDescription CreateBlockingCollider(IReadOnlyList<OBB> obbs) { }

	private static BoxColliderDescription CreateBlockingCollider(in OBB obb) { }

	public static BoxColliderDescription[] CreateBlockingColliders(IReadOnlyList<OBB> obbs) { }

	private static void FindEntitiesToTeleportOut(AABB aabb, IReadOnlyList<OBB> obbs, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId ignoreBodyId, List<PhysicsBodyId> bodyIds, List<Int32> characters, List<Int32> vehicles) { }

	public static OrientedPoint GetDefaultRespawnPoint(PlotModel plotModel) { }

	public static OrientedPoint GetDefaultSpawnPoint(PlotModel plotModel) { }

	private static Vector3 GetLootTeleportOutPosition(int pointIndex, IReadOnlyList<Vector3> teleportOutPoints) { }

	public static OrientedPoint GetRentCarSpawnPoint(PlotModel plotModel) { }

	private static Vector3 GetTeleportPosition(RaycastModel raycastModel, PhysicsData physicsData, Vector3 position) { }

	public static bool IsCharacterInsideEnemyBase(BattleCharacterModel model, BattleModeDescription battleMode, WorldEntitiesModel worldEntitiesModel, IRegularGrids regularGrids, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	public static bool IsEnemyOwnedPlot(int characterId, PlotModel plotModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	public static bool IsPlotBuildingsEmptyOrRaided(PlotModel plotModel) { }

	public static bool IsVehicleInObbs(IReadOnlyList<OBB> obbs, VehicleModel vehicleModel) { }

	public static void TeleportCharactersAndVehiclesOut(AABB aabb, IReadOnlyList<OBB> obbs, IReadOnlyList<OrientedPoint> characterTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleTeleportOutPoints, WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, RaycastModel raycastModel, PhysicsBodyId ignoreBodyId) { }

	public static void TeleportCharactersAndVehiclesOut(AABB aabb, IReadOnlyList<OBB> obbs, Vector3 characterTeleportOutPosition, IReadOnlyList<OrientedPoint> vehicleTeleportOutPoints, WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, RaycastModel raycastModel, PhysicsBodyId ignoreBodyId) { }

	private static void TeleportCharactersOut(Vector3 position, WorldEntitiesModel worldEntitiesModel, RaycastModel raycastModel, PhysicsData physicsData, List<Int32> characters) { }

	private static void TeleportCharactersOut(IReadOnlyList<OrientedPoint> points, WorldEntitiesModel worldEntitiesModel, RaycastModel raycastModel, PhysicsData physicsData, List<Int32> characters) { }

	public static void TeleportLootsOut(AABB aabb, IReadOnlyList<OBB> obbs, IReadOnlyList<Vector3> teleportOutPoints, IRegularGrids grids, WorldEntitiesModel worldEntitiesModel, Dictionary<Int32, EntityGridModel> entityGridModels, TeleportWorldModel teleportWorldModel, long now) { }

	private static void TeleportVehiclesOut(IReadOnlyList<OrientedPoint> points, WorldEntitiesModel worldEntitiesModel, RaycastModel raycastModel, PhysicsData physicsData, List<Int32> vehicles) { }

	public static bool TryGetPlotByCharacterPosition(BattleCharacterModel battleCharacter, WorldEntitiesModel worldEntitiesModel, IRegularGrids grids, out PlotModel resultPlotModel) { }

	private static void UpdateLootEntityGrid(int id, Vector3 position, IRegularGrid grid, Dictionary<Int32, EntityGridModel> entityGridModels) { }

}

