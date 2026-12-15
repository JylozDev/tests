namespace Models.Physics.NarrowPhase.NarrowPhaseCallbacks;

public interface INarrowPhaseCallback
{

	public void PrepareRuntimeBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public void PrepareRuntimeVsBakedBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref StaticBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public void UpdateRuntimeBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, PhysicsBodyId bodyId2, ref RigidBodyData body2, in Span<ManifoldPoint>& manifoldPoints, in Span<NarrowPhaseContactPointInfo>& manifoldInfos) { }

	public void UpdateRuntimeVsBakedBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, in Span<ManifoldPoint>& manifoldPoints, in Span<NarrowPhaseContactPointInfo>& manifoldInfos) { }

}

