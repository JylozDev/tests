namespace UnityEngine.Accessibility;

public class AccessibilityHierarchy
{
	private static readonly List<WeakReference`1<AccessibilityHierarchy>> s_LiveHierarchies; //Field offset: 0x0
	internal readonly Dictionary<Int32, AccessibilityNode> nodes; //Field offset: 0x10
	private List<AccessibilityNode> m_RootNodes; //Field offset: 0x18

	public IReadOnlyList<AccessibilityNode> rootNodes
	{
		 get { } //Length: 5
	}

	private static AccessibilityHierarchy() { }

	[CompilerGenerated]
	internal static AccessibilityNode <TryGetNodeAt>g__FindNodeContainingPoint|17_0(IList<AccessibilityNode> nodes, Vector2 pos) { }

	internal void AllocateNative() { }

	internal void FreeNative() { }

	public IReadOnlyList<AccessibilityNode> get_rootNodes() { }

	internal void RefreshNodeFramesWithoutResetting() { }

	public bool TryGetNode(int id, out AccessibilityNode node) { }

	public bool TryGetNodeAt(float horizontalPosition, float verticalPosition, out AccessibilityNode node) { }

}

