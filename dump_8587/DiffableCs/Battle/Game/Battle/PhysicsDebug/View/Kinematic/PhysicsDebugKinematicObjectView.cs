namespace Game.Battle.PhysicsDebug.View.Kinematic;

public class PhysicsDebugKinematicObjectView : MonoBehaviour
{
	private CollidersDescription _colliders; //Field offset: 0x20
	private Color _color; //Field offset: 0x28

	public PhysicsDebugKinematicObjectView() { }

	private void OnDrawGizmos() { }

	public void SetCollidersForRender(CollidersDescription colliders, Color color) { }

}

