namespace UnityEngine.Accessibility;

internal static class AccessibilityHierarchyService
{
	private static AccessibilityHierarchy s_ActiveHierarchy; //Field offset: 0x0

	internal static AccessibilityHierarchy activeHierarchy
	{
		internal get { } //Length: 54
		internal set { } //Length: 292
	}

	internal static AccessibilityHierarchy get_activeHierarchy() { }

	internal static IReadOnlyList<AccessibilityNode> GetRootNodes() { }

	internal static void set_activeHierarchy(AccessibilityHierarchy value) { }

	internal static bool TryGetNode(int id, out AccessibilityNode node) { }

	internal static bool TryGetNodeAt(float x, float y, out AccessibilityNode node) { }

}

