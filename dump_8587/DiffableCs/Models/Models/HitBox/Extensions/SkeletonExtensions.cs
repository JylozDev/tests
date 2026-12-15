namespace Models.HitBox.Extensions;

public static class SkeletonExtensions
{

	public static int GetChildren(SkeletonConfig skeletonDescription, int boneIndex, Span<Int32> result) { }

	public static int GetHierarchy(SkeletonConfig skeletonDescription, int boneIndex, Span<Int32> bonesResult) { }

	public static int GetHierarchyWithParents(SkeletonConfig skeletonDescription, int boneIndex, int boneParent, Span<Int32> bonesResult, Span<Int32> parentsResult) { }

}

