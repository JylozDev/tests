namespace Models.Physics.NarrowPhase.NarrowPhaseCallbacks;

public class DefaultNarrowPhaseCallback : INarrowPhaseCallback
{

	public DefaultNarrowPhaseCallback() { }

	private override void Models.Physics.NarrowPhase.NarrowPhaseCallbacks.INarrowPhaseCallback.UpdateRuntimeBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, PhysicsBodyId bodyId2, ref RigidBodyData body2, in Span<ManifoldPoint>& manifoldPoints, in Span<NarrowPhaseContactPointInfo>& manifoldInfos) { }

	private override void Models.Physics.NarrowPhase.NarrowPhaseCallbacks.INarrowPhaseCallback.UpdateRuntimeVsBakedBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, in Span<ManifoldPoint>& manifoldPoints, in Span<NarrowPhaseContactPointInfo>& manifoldInfos) { }

	public override void PrepareRuntimeBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public override void PrepareRuntimeVsBakedBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref StaticBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public void UpdateRuntimeBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, PhysicsBodyId bodyId2, ref RigidBodyData body2, in Span<ManifoldPoint>& manifoldPoints, in Span<NarrowPhaseContactPointInfo>& manifoldInfos) { }

	public void UpdateRuntimeVsBakedBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, in Span<ManifoldPoint>& manifoldPoints, in Span<NarrowPhaseContactPointInfo>& manifoldInfos) { }

}

