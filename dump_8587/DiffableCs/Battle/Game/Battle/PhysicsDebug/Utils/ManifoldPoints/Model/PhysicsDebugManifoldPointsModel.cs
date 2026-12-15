namespace Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Model;

public class PhysicsDebugManifoldPointsModel
{

	public PhysicsDebugManifoldPointsModel() { }

	public int AddManifoldPoint(ref PhysicsDebugManifoldData data, in ManifoldPoint manifoldPoint) { }

	public void ClearManifoldPoints(ref PhysicsDebugManifoldData data) { }

	public void OnDrawGizmos(ref PhysicsDebugManifoldData data, in Vector3 position, in Vector3 linearVelocity, in Vector3 angularVelocity) { }

}

