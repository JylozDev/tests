namespace Game.Battle.Entities.Vehicles.Updaters;

public class VehiclesSearchCollisionPointsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__25_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <CalculateVehiclesContactPoints>b__25_0(int type) { }

	}

	private struct VehicleShapeCacheItemData
	{
		public Vector3 Position; //Field offset: 0x0
		public Quaternion Orientation; //Field offset: 0xC
		public ShapeType ShapeType; //Field offset: 0x1C
		public int ShapeId; //Field offset: 0x20

	}

	private struct VehiclesSearchItemData
	{
		public float SqrDistanceToPointOfView; //Field offset: 0x0
		public PhysicsBodyId BodyId; //Field offset: 0x4
		public Vector3 CenterOfMassPosition; //Field offset: 0xC
		public Quaternion CenterOfMassOrientation; //Field offset: 0x18
		public Vector3 LinearVelocity; //Field offset: 0x28
		public Vector3 AngularVelocity; //Field offset: 0x34
		public Vector3 BoundingBoxPosition; //Field offset: 0x40
		public Quaternion BoundingBoxOrientation; //Field offset: 0x4C
		public Vector3 BoundingBoxSize; //Field offset: 0x5C
		public int CenterOfMassTransformMatrixPointer; //Field offset: 0x68

	}

	private const int _queryExcludeFilter = 256; //Field offset: 0x0
	private const int _matrixSize = 16; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly PredictionSimulationModel _predictionSimulationModel; //Field offset: 0x18
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x20
	private readonly IVehiclesCollisionsModel _vehiclesCollisionsModel; //Field offset: 0x28
	private readonly bool _enableDebug; //Field offset: 0x30
	private readonly byte _vehicleSurfaceType; //Field offset: 0x31
	private readonly PhysicsListData<VehiclesSearchItemData> _vehicles; //Field offset: 0x38
	private readonly Dictionary<PhysicsBodyId, Int32> _bodyIdToVehicleIndex; //Field offset: 0x40
	private Single[] _vehiclesCenterOfMassTransformMatricesCache; //Field offset: 0x48
	private readonly PhysicsListData<VehicleShapeCacheItemData> _vehicleShapesCache; //Field offset: 0x50
	private readonly List<PhysicsBodyId> _bodiesQueryResult; //Field offset: 0x58
	private readonly HashSet<ValueTuple`2<PhysicsBodyId, PhysicsBodyId>> _vehicleVsVehicleManifoldsUsed; //Field offset: 0x60
	private readonly float _searchSqrRadius; //Field offset: 0x68
	private readonly int _maxVehiclesCount; //Field offset: 0x6C
	private readonly float _terrainFilterCos; //Field offset: 0x70
	private readonly ManifoldPoint[] _manifolds; //Field offset: 0x78

	public VehiclesSearchCollisionPointsUpdater(IBattleEntitiesModel battleEntitiesModel, PredictionSimulationModel predictionSimulationModel, PhysicsSceneModel physicsSceneModel, IVehiclesCollisionsModel vehiclesCollisionsModel, VehiclesCollisionPointsViewDescription settings, bool enableDebug = false, byte vehicleSurfaceType = 10, int vehiclesCapacity = 32, int vehiclesShapesCacheCapacity = 4) { }

	private void CalculateVehiclesContactPoints() { }

	private void CalculateVehiclesTransforms() { }

	private void ClearOldContactsForVehiclesWithoutPrediction() { }

	private void DebugAABB(in AABB aabb) { }

	private void DebugBoundingBox(in Vector3 position, in Quaternion orientation, in Vector3 size) { }

	private void DebugPointOfView(in Vector3 pointOfView) { }

	private void DebugVehiclesList() { }

	private void FindAllNotPredictedVehiclesFromPointOfViewInRadius(in Vector3 pointOfView) { }

	private Vector3 GetPointOfView() { }

	private void SortVehiclesByDistanceAndLimitByMaxVehiclesCount() { }

	public override void Update() { }

}

