namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "bodyId", "linksTickData", "sleepTickData", "physicsAwakeObserver", "wheels", "isPartialPrediction", "isServer", "wheelLink", "wheelGround", "primitive", null})]
public abstract class VehicleControllerWheelGroundCheckSystem : System<ValueTuple`8<Int32, PhysicsBodyId, VehicleLinksTickDataModel, VehicleSleepTickDataModel, PhysicsAwakeObserverModel, ValueTuple`3<VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, IPrimitiveModel`1<Byte>>[], Boolean, ValueTuple`1<Boolean>>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Tick>b__11_0(int type) { }

	}

	private class GroundInfoCalculationInput
	{
		public float RayDirectionX; //Field offset: 0x10
		public float RayDirectionY; //Field offset: 0x14
		public float RayDirectionZ; //Field offset: 0x18
		public int RaysCount; //Field offset: 0x1C
		public GroundInfoCalculationRayInput[] Rays; //Field offset: 0x20

		public GroundInfoCalculationInput(int capacity = 4) { }

	}

	private class GroundInfoCalculationOutput
	{
		public GroundInfoCalculationRayOutput[] Rays; //Field offset: 0x10

		public GroundInfoCalculationOutput(int capacity = 4) { }

	}

	private struct GroundInfoCalculationRayInput
	{
		public float RayFromX; //Field offset: 0x0
		public float RayFromY; //Field offset: 0x4
		public float RayFromZ; //Field offset: 0x8
		public float RayDistance; //Field offset: 0xC

	}

	private struct GroundInfoCalculationRayOutput
	{
		public bool GroundFound; //Field offset: 0x0
		public PhysicsBodyId GroundBodyId; //Field offset: 0x4
		public float GroundContactNormalX; //Field offset: 0xC
		public float GroundContactNormalY; //Field offset: 0x10
		public float GroundContactNormalZ; //Field offset: 0x14
		public float GroundContactDistance; //Field offset: 0x18
		public byte GroundContactSurfaceType; //Field offset: 0x1C

	}

	private const float _trianglesRaycastEps = 0,001; //Field offset: 0x0
	private const int _terrainRaycastIterationLimit = 8; //Field offset: 0x0
	private const int _ignoreBodyTypeFilter = 268; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x40
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x48
	private readonly List<PhysicsBodyId> _overlapsQueryBodiesResult; //Field offset: 0x50
	private readonly GroundInfoCalculationInput _groundInfoCalculationInput; //Field offset: 0x58
	private readonly GroundInfoCalculationOutput _groundInfoCalculationOutput; //Field offset: 0x60
	private readonly List<PhysicsBodyId> _transparentBodies; //Field offset: 0x68

	protected VehicleControllerWheelGroundCheckSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel) { }

	private void CalculateGroundInfoVsBakedBody(PhysicsStaticShapesData staticShapes, GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in StaticBodyData body) { }

	private void CalculateGroundInfoVsBox(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in RigidBodyData body, in BoxShapeData box) { }

	private void CalculateGroundInfoVsBoxShape(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in Vector3 bodyPosition, in Quaternion bodyOrientation, float boxWidth, float boxHeight, float boxLength, byte boxSurfaceType) { }

	private void CalculateGroundInfoVsCapsule(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in RigidBodyData body, in CapsuleShapeData capsule) { }

	private void CalculateGroundInfoVsCapsuleShape(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in Vector3 bodyPosition, in Vector3 capsuleUp, float capsuleLength, float capsuleRadius, byte capsuleSurfaceType) { }

	private void CalculateGroundInfoVsHull(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in RigidBodyData body, in RuntimeHullShapeData hull, PhysicsLinkedListData<HullShapeData> hullData) { }

	private void CalculateGroundInfoVsHullShape(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in Vector3 bodyPosition, in Quaternion bodyOrientation, in HullShapeData hull, byte hullSurfaceType) { }

	private void CalculateGroundInfoVsRuntimeBody(PhysicsShapesData shapes, GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in RigidBodyData body) { }

	private void CalculateGroundInfoVsStaticBox(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in StaticBoxShapeData box) { }

	private void CalculateGroundInfoVsStaticCapsule(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in StaticCapsuleShapeData capsule) { }

	private void CalculateGroundInfoVsStaticHull(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in StaticHullShapeData hull, PhysicsLinkedListData<HullShapeData> hullData) { }

	private void CalculateGroundInfoVsStaticTriangle(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in StaticTriangleShapeData triangle) { }

	private void CalculateGroundInfoVsTerrain(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in RigidBodyData body, in TerrainShapeData terrain) { }

	private bool CalculateGroundInfoVsTerrainTriangle(ref VehicleWheelsGroundCheckTerrainTriangleRaycastData data) { }

	private void CalculateGroundInfoVsTriangle(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in TriangleShapeData triangle) { }

	private void CalculateGroundInfoVsTriangleShape(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, in Vector3 worldPositionA, in Vector3 worldPositionB, in Vector3 worldPositionC, byte surfaceType) { }

	protected abstract void DebugLogGroundFound(int entityId, int wheelIndex, VehicleWheelGroundTickDataModel wheelGroundTickData) { }

	protected abstract void DebugLogGroundNotFound(int entityId, int wheelIndex) { }

	private bool IsTransparentBody(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId) { }

	private void PrepareGroundInfoCalculationData(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, VehicleLinksTickDataModel linksTickData, ValueTuple<VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, IPrimitiveModel`1<Byte>>[] wheels) { }

	private bool ShouldIgnoreBakedBody(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId) { }

	private bool ShouldIgnoreRuntimeBody(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId) { }

	protected virtual void Tick(ITick tick) { }

	private void UpdateGroundInfoCalculationData(GroundInfoCalculationInput input, GroundInfoCalculationOutput output) { }

}

