namespace Unity.Hierarchy;

[Flags]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyTraversalDirection.h")]
public enum HierarchyTraversalDirection : uint
{
	Parents = 0,
	Children = 1,
}

