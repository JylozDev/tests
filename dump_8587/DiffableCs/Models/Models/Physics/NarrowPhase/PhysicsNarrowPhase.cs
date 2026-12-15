namespace Models.Physics.NarrowPhase;

public static class PhysicsNarrowPhase
{
	private const int _pcmMaxPointsCount = 4; //Field offset: 0x0
	private const float _pcmLoseContactSqrDistance = 0,0025; //Field offset: 0x0
	private const float _pcmLoseContactNormalDot = 0,98; //Field offset: 0x0
	private const float _pcmSamePointSqrDistance = 0,01; //Field offset: 0x0
	private const float _pcmDepthAlignDistance = 0,001; //Field offset: 0x0
	private const float _pcmDepthAlignNormalDot = 0,98; //Field offset: 0x0

	public static PhysicsNarrowPhaseData BuildData() { }

	public static void CollectContactCalculationsResult(PhysicsData data, PhysicsManifoldOutputData manifoldOutput, BroadPhaseContactData[] broadPhaseContacts, PhysicsListData<ManifoldPoint> contactPointsManifolds, PhysicsListData<NarrowPhaseContactPointInfo> contactPointsInfo, PhysicsListData<ManifoldPoint> contactPointsManifoldsPrev, PhysicsListData<NarrowPhaseContactPointInfo> contactPointsInfoPrev) { }

	private static void HandlePCM(PhysicsNarrowPhaseData narrowPhaseData, int oldContactPointsStartPointer, int oldContactPointsCount, PhysicsListData<ManifoldPoint> oldContactPointsManifolds, PhysicsListData<NarrowPhaseContactPointInfo> oldContactPointsInfo, int newContactPointsCount, PhysicsListData<ManifoldPoint> newContactPointsManifolds, PhysicsListData<NarrowPhaseContactPointInfo> newContactPointsInfo, in Span<Single>& transformMatrix1, in Span<Single>& transformMatrix2) { }

	public static void MakeContactCalculations(in ManifoldSettings manifoldSettings, PhysicsListData<NarrowPhaseContactCache> contactCachesPrev, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public static void PrepareBoxVsBoxContactCalculations(in Vector3 position1, in Quaternion orientation1, in Vector3 size1, byte surfaceType1, in Vector3 position2, in Quaternion orientation2, in Vector3 size2, byte surfaceType2, float restitution, float friction, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	private static void PrepareDefaultMultiShapeRuntimeBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	private static void PrepareDefaultMultiShapeRuntimeVsBakedBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref StaticBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public static void PrepareDefaultRuntimeBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public static void PrepareDefaultRuntimeVsBakedBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref StaticBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	private static void PrepareDefaultSingleShapeRuntimeBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	private static void PrepareDefaultSingleShapeRuntimeVsBakedBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref StaticBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public static void PreparePlayerVsPlayerContactCalculations(in Vector3 position1, float length1, float radius1, byte surfaceType1, float restitution1, float friction1, in Vector3 position2, float length2, float radius2, byte surfaceType2, float restitution2, float friction2, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public static void PrepareSphereVsSphereContactCalculations(in Vector3 position1, float radius1, byte surfaceType1, in Vector3 position2, float radius2, byte surfaceType2, float restitution, float friction, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

}

