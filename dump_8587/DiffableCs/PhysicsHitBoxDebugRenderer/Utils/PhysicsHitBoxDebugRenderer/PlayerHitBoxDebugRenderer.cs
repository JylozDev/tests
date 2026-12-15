namespace Utils.PhysicsHitBoxDebugRenderer;

public class PlayerHitBoxDebugRenderer : IPlayerHitBoxDebugRenderer
{

	public PlayerHitBoxDebugRenderer() { }

	private static void DrawHitBoxLocalAABB(HitBoxesData data, in HitBoxData hitBox, Color color) { }

	private static void DrawHitBoxShapes(HitBoxesData data, in HitBoxData hitBox, Color color) { }

	public override void OnDrawGizmosHitBoxGlobalAABB(HitBoxesData data, Color color) { }

	public override void OnDrawGizmosHitBoxGlobalAABB(HitBoxesData data, PhysicsBodyId excludedBodyId, Color color) { }

	public override void OnDrawGizmosHitBoxLocalAABB(HitBoxesData data, Color color) { }

	public override void OnDrawGizmosHitBoxLocalAABB(HitBoxesData data, PhysicsBodyId excludedBodyId, Color color) { }

	public override void OnDrawGizmosHitBoxShapes(HitBoxShapesData shapes, Color color) { }

	public override void OnDrawGizmosHitBoxShapes(HitBoxesData data, PhysicsBodyId excludedBodyId, Color color) { }

}

