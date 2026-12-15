namespace Unity.Hierarchy;

[NativeHeader("Modules/HierarchyCore/Public/HierarchyPropertyStorageType.h")]
public enum HierarchyPropertyStorageType : int
{
	Sparse = 0,
	Dense = 1,
	Blob = 2,
	Default = 1,
}

