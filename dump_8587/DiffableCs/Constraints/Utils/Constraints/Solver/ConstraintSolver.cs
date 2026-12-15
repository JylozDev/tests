namespace Utils.Constraints.Solver;

public static class ConstraintSolver
{

	private static int AddAimConstraint(ConstraintSolverData data, AimConstraintComponent aimConstraint) { }

	private static int AddConstraintEntity(ConstraintSolverData data, Transform entityTransform) { }

	public static void AddConstraintIsland(ConstraintSolverData data, ConstraintIslandComponent islandComponent) { }

	private static int AddHierarchyNode(ConstraintSolverData data, in ConstraintHierarchyNodeComponentData hierarchyNodeComponentData) { }

	private static int AddLookAtConstraint(ConstraintSolverData data, LookAtConstraintComponent lookAtConstraint) { }

	private static int AddPositionConstraint(ConstraintSolverData data, PositionConstraintComponent positionConstraint) { }

	[Conditional("DEVELOP")]
	private static void AimConstraintValidation(GameObject context, AimConstraintComponent aimConstraint) { }

	public static ConstraintSolverData BuildData(int islandsCapacity = 16, int constraintsCapacity = 16, int entitiesCapacity = 16, int hierarchyNodesCapacity = 16) { }

	[Conditional("DEVELOP")]
	private static void ConstraintIslandValidation(ConstraintSolverData data, ConstraintIslandComponent islandComponent) { }

	private static void DisposeNativeArray(ref NativeArray<T>& array) { }

	private static void DisposeTransformAccessArray(ref TransformAccessArray array) { }

	public static void FreeData(ConstraintSolverData data) { }

	[Conditional("DEVELOP")]
	private static void HierarchyNodeValidation(GameObject context, in ConstraintHierarchyNodeComponentData hierarchyNodeComponentData) { }

	[Conditional("DEVELOP")]
	private static void LookAtConstraintValidation(GameObject context, LookAtConstraintComponent lookAtConstraint) { }

	[Conditional("DEVELOP")]
	private static void PositionConstraintValidation(GameObject context, PositionConstraintComponent positionConstraint) { }

	private static void RemoveAimConstraint(ConstraintSolverData data, int id) { }

	private static void RemoveConstraintEntity(ConstraintSolverData data, int id) { }

	public static void RemoveConstraintIsland(ConstraintSolverData data, ConstraintIslandComponent islandComponent) { }

	private static void RemoveHierarchyNode(ConstraintSolverData data, int id) { }

	private static void RemoveLookAtConstraint(ConstraintSolverData data, int id) { }

	private static void RemovePositionConstraint(ConstraintSolverData data, int id) { }

	private static void ResizeNativeArray(ref NativeArray<T>& array, int capacity) { }

	public static void SetEnabledForConstraintIsland(ConstraintSolverData data, ConstraintIslandComponent islandComponent, bool value) { }

	public static void Solve(ConstraintSolverData data, int iterationsCount, int prepareBatchSize, int solveBatchSize) { }

	private static void UpdateCapacityForNativeArray(ref NativeArray<T>& array, int capacity) { }

}

