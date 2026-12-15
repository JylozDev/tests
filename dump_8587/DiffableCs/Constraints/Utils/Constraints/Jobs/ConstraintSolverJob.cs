namespace Utils.Constraints.Jobs;

[BurstCompile]
public struct ConstraintSolverJob : IJobParallelFor
{
	[ReadOnly]
	public NativeArray<ConstraintIslandData> Islands; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<ConstraintHierarchyNodeData> HierarchyNodes; //Field offset: 0x10
	[ReadOnly]
	public NativeArray<AimConstraintData> AimConstraints; //Field offset: 0x20
	[ReadOnly]
	public NativeArray<PositionConstraintData> PositionConstraints; //Field offset: 0x30
	[ReadOnly]
	public NativeArray<LookAtConstraintData> LookAtConstraints; //Field offset: 0x40
	public NativeArray<ConstraintEntityData> Entities; //Field offset: 0x50
	[ReadOnly]
	public int IterationsCount; //Field offset: 0x60

	private static bool Approximately(in float3 v1, in float3 v2, float eps) { }

	private static bool Approximately(in quaternion q1, in quaternion q2, float eps) { }

	public override void Execute(int index) { }

	private static bool SolveAimConstraint(in AimConstraintData aimConstraint, in Span<ConstraintEntityData>& entities) { }

	private static void SolveIsland(in ReadOnlySpan<ConstraintHierarchyNodeData>& hierarchyNodes, in ReadOnlySpan<AimConstraintData>& aimConstraints, in ReadOnlySpan<PositionConstraintData>& positionConstraints, in ReadOnlySpan<LookAtConstraintData>& lookAtConstraints, in Span<ConstraintEntityData>& entities, int iterationsCount) { }

	private static bool SolveLookAtConstraint(in LookAtConstraintData lookAtConstraint, in Span<ConstraintEntityData>& entities) { }

	private static bool SolvePositionConstraint(in PositionConstraintData positionConstraint, in Span<ConstraintEntityData>& entities) { }

	private static void UpdateHierarchyNode(in ConstraintHierarchyNodeData hierarchyNode, in Span<ConstraintEntityData>& entities) { }

}

