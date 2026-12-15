namespace Models.Physics.Manifolds;

public static class PhysicsManifoldOutput
{

	public static void ClearData(PhysicsManifoldOutputData data) { }

	public static void LinkContactWithManifoldTestOutput(PhysicsManifoldOutputData data, int contactId, int manifoldTestOutputPointersStartIndex, int manifoldTestOutputPointersCount) { }

	public static int ReserveManifoldTestOutput(PhysicsManifoldOutputData data, int maxContactPointsCount) { }

}

