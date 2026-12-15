namespace Models.Physics.NarrowPhase.NarrowPhaseCallbacks;

public class ShooterNarrowPhaseCallback : INarrowPhaseCallback
{
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x10

	public ShooterNarrowPhaseCallback(PhysicsBodiesModel physicsBodiesModel) { }

	private void HandleFrictionCarVsEnvironment(in Span<Single>& vehicleTransformMatrix, bool reversed, in Span<ManifoldPoint>& manifoldPoints, in Span<NarrowPhaseContactPointInfo>& manifoldInfos) { }

	private bool IsSet(int userType, int flag) { }

	private override void Models.Physics.NarrowPhase.NarrowPhaseCallbacks.INarrowPhaseCallback.UpdateRuntimeBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, PhysicsBodyId bodyId2, ref RigidBodyData body2, in Span<ManifoldPoint>& manifoldPoints, in Span<NarrowPhaseContactPointInfo>& manifoldInfos) { }

	private override void Models.Physics.NarrowPhase.NarrowPhaseCallbacks.INarrowPhaseCallback.UpdateRuntimeVsBakedBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, in Span<ManifoldPoint>& manifoldPoints, in Span<NarrowPhaseContactPointInfo>& manifoldInfos) { }

	private void PreparePlayerVsPlayerContactCalculations(BattleCharacterModel player1, BattleCharacterModel player2, ref RigidBodyData body1, ref RigidBodyData body2, ref PlayerShapeData playerShape1, ref PlayerShapeData playerShape2, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public override void PrepareRuntimeBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public override void PrepareRuntimeVsBakedBodiesContactCalculations(PhysicsData data, ref BroadPhaseContactData broadPhaseContact, ref RigidBodyData body1, ref StaticBodyData body2, PhysicsListData<NarrowPhaseContactCache> contactCaches, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	private void PrepareVehicleVsVehicleContactCalculations(VehicleModel vehicle1, VehicleModel vehicle2, ref RigidBodyData body1, ref RigidBodyData body2, PhysicsManifoldInputData manifoldInput, PhysicsManifoldOutputData manifoldOutput) { }

	public void UpdateRuntimeBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, PhysicsBodyId bodyId2, ref RigidBodyData body2, in Span<ManifoldPoint>& manifoldPoints, in Span<NarrowPhaseContactPointInfo>& manifoldInfos) { }

	public void UpdateRuntimeVsBakedBodiesContactPoints(PhysicsBodyId bodyId1, ref RigidBodyData body1, in Span<ManifoldPoint>& manifoldPoints, in Span<NarrowPhaseContactPointInfo>& manifoldInfos) { }

}

