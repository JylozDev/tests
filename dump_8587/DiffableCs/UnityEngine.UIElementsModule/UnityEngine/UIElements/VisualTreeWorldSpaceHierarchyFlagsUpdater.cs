namespace UnityEngine.UIElements;

internal class VisualTreeWorldSpaceHierarchyFlagsUpdater : VisualTreeHierarchyFlagsUpdater
{

	public VisualTreeWorldSpaceHierarchyFlagsUpdater() { }

	private static void DirtyBoundingBoxHierarchy(VisualElement ve) { }

	private static void DirtyParentHierarchy(VisualElement ve, VisualElementFlags flags) { }

	private static VisualElementFlags GetParentMustDirtyFlags(VisualElement ve) { }

	public virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	public virtual void Update() { }

}

