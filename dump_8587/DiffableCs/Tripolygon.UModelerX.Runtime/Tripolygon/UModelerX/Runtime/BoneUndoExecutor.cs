namespace Tripolygon.UModelerX.Runtime;

public class BoneUndoExecutor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<List`1<Transform>, Int32> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <GetCommonAncestor>b__3_0(List<Transform> p) { }

	}


	public BoneUndoExecutor() { }

	public static void CopyBoneTree(Transform inRootBoneTransform, Transform inDestTransform) { }

	public static Transform CreateObject(Transform inParentTransform, string inBoneName, Vector3 position, Quaternion rotation, Vector3 scale, bool worldPositionStay) { }

	public static void DeleteAllChildObject(Transform parent) { }

	public static void DeleteBone(Transform inDeleteTransform) { }

	private static void DeleteObject(Transform bone, bool moveBonePosition) { }

	public static void DestroyAllChildBoneWitoutUModelerX(Transform inDeleteTransform, Transform dontDeleteTransform) { }

	public static List<Transform> GetAllParents(Transform targetTransform) { }

	public static List<Transform> GetAllTransform(Transform targetTransform) { }

	public static Transform GetCommonAncestor(IEnumerable<Transform> transforms) { }

	private static List<Transform> GetPathToRoot(Transform transform) { }

	public static void MoveBone(Transform inTransform, Transform inParentTransform, bool worldPositionStay) { }

	public static void RemoveBone(Transform inRemoveTransform) { }

	public static void RenameGameObject(GameObject renameObject, string boneName) { }

	public static Transform ReplaceBoneTree(Transform inSourceRootTransform, Transform inSourceTargetTransform, Transform inReplaceTransform) { }

}

