namespace Utils.PhysicsHitBoxDebugRenderer;

public interface IPlayerHitBoxDebugRenderer
{

	public void OnDrawGizmosHitBoxGlobalAABB(HitBoxesData data, Color color) { }

	public void OnDrawGizmosHitBoxGlobalAABB(HitBoxesData data, PhysicsBodyId excludedBodyId, Color color) { }

	public void OnDrawGizmosHitBoxLocalAABB(HitBoxesData data, Color color) { }

	public void OnDrawGizmosHitBoxLocalAABB(HitBoxesData data, PhysicsBodyId excludedBodyId, Color color) { }

	public void OnDrawGizmosHitBoxShapes(HitBoxShapesData shapes, Color color) { }

	public void OnDrawGizmosHitBoxShapes(HitBoxesData data, PhysicsBodyId excludedBodyId, Color color) { }

}

