namespace Models.Physics.Manifolds;

public static class PhysicsManifold
{

	private static void InverseManifoldPoints(in Span<ManifoldPoint>& manifoldPoints) { }

	private static void MakeBatchContactCalculationsForManifoldTestsInput(PhysicsManifoldTestsInputData<T> manifoldTestsInput, PhysicsManifoldOutputData manifoldOutput, in ManifoldSettings manifoldSettings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldBatchTestDelegate<T>& manifoldBatchTest) { }

	public static void MakeContactCalculations(PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput, in ManifoldSettings manifoldSettings, PhysicsListData<NarrowPhaseContactCache> contactCachesPrev, PhysicsListData<NarrowPhaseContactCache> contactCaches) { }

	private static void MakeContactCalculationsForManifoldTestsInput(PhysicsManifoldTestsInputData<T> manifoldTestsInput, PhysicsManifoldOutputData manifoldOutput, in ManifoldSettings manifoldSettings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestDelegate<T>& manifoldTest) { }

	public static void PrepareBoxVsBoxContactCalculations(in Vector3 bodyPosition1, in Quaternion bodyOrientation1, in Vector3 position1, in Quaternion orientation1, in Vector3 size1, byte surfaceType1, in Vector3 bodyPosition2, in Quaternion bodyOrientation2, in Vector3 position2, in Quaternion orientation2, in Vector3 size2, byte surfaceType2, float restitution, float friction, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	private static T PrepareManifoldTest(PhysicsManifoldTestsInputData<T> manifoldTestsInput, PhysicsManifoldOutputData manifoldOutput, in Vector3 bodyPosition1, in Quaternion bodyOrientation1, float restitution1, float friction1, in Vector3 bodyPosition2, in Quaternion bodyOrientation2, float restitution2, float friction2, bool inverseResult, int maxContactsCount) { }

	public static void PreparePlayerVsPlayerContactCalculations(in Vector3 bodyPosition1, in Quaternion bodyOrientation1, in Vector3 position1, float length1, float radius1, byte surfaceType1, float restitution1, float friction1, in Vector3 bodyPosition2, in Quaternion bodyOrientation2, in Vector3 position2, float length2, float radius2, byte surfaceType2, float restitution2, float friction2, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public static void PrepareRuntimeBodiesContactCalculations(PhysicsData data, PhysicsBodyId bodyId1, in Vector3 bodyPosition1, in Quaternion bodyOrientation1, in Vector3 position1, in Quaternion orientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, in Vector3 bodyPosition2, in Quaternion bodyOrientation2, in Vector3 position2, in Quaternion orientation2, ShapeType shapeType2, int shapeId2, int contactCachePrevIndex, int contactCacheIndex, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public static void PrepareRuntimeVsBakedBodiesContactCalculations(PhysicsData data, PhysicsBodyId bodyId1, in Vector3 bodyPosition1, in Quaternion bodyOrientation1, in Vector3 position1, in Quaternion orientation1, ShapeType shapeType1, int shapeId1, PhysicsBodyId bodyId2, StaticShapeType shapeType2, int shapeId2, int contactCachePrevIndex, int contactCacheIndex, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public static void PrepareSphereVsSphereContactCalculations(in Vector3 bodyPosition1, in Quaternion bodyOrientation1, in Vector3 position1, float radius1, byte surfaceType1, in Vector3 bodyPosition2, in Quaternion bodyOrientation2, in Vector3 position2, float radius2, byte surfaceType2, float restitution, float friction, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	private static void RecalculateLocalsRelativeToBodyTransform(in PhysicsManifoldTestsInputBodiesData bodies, in Span<ManifoldPoint>& manifoldPoints) { }

	private static void StoreManifoldInfoForManifoldPoints(in Span<NarrowPhaseContactPointInfo>& manifoldInfos, in NarrowPhaseContactPointInfo manifoldInfo) { }

}

