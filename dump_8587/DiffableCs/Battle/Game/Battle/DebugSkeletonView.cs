namespace Game.Battle;

public class DebugSkeletonView : MonoBehaviour
{
	[SerializeField]
	private Transform _root; //Field offset: 0x20
	[SerializeField]
	private Transform[] _transforms; //Field offset: 0x28
	[SerializeField]
	private Color _link; //Field offset: 0x30
	[SerializeField]
	private Color _node; //Field offset: 0x40

	public DebugSkeletonView() { }

	private void DrawChild(Transform parent) { }

	private void OnDrawGizmos() { }

}

