namespace UnityMeshSimplifier;

public static class LODGenerator
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Renderer, <>f__AnonymousType0`2<Renderer, MeshFilter>> <>9__7_0; //Field offset: 0x8
		public static Func<<>f__AnonymousType0`2<Renderer, MeshFilter>, Boolean> <>9__7_1; //Field offset: 0x10
		public static Func<<>f__AnonymousType0`2<Renderer, MeshFilter>, MeshRenderer> <>9__7_2; //Field offset: 0x18
		public static Func<Renderer, Boolean> <>9__7_3; //Field offset: 0x20
		public static Func<Renderer, SkinnedMeshRenderer> <>9__7_4; //Field offset: 0x28
		public static Func<SkinnedMeshRenderer, Boolean> <>9__13_0; //Field offset: 0x30
		public static Func<SkinnedMeshRenderer, Boolean> <>9__13_1; //Field offset: 0x38
		public static Func<SkinnedMeshRenderer, Boolean> <>9__13_2; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal bool <CombineSkinnedMeshes>b__13_0(SkinnedMeshRenderer renderer) { }

		internal bool <CombineSkinnedMeshes>b__13_1(SkinnedMeshRenderer renderer) { }

		internal bool <CombineSkinnedMeshes>b__13_2(SkinnedMeshRenderer renderer) { }

		internal <>f__AnonymousType0<Renderer, MeshFilter> <GenerateLODs>b__7_0(Renderer renderer) { }

		internal bool <GenerateLODs>b__7_1(<>f__AnonymousType0<Renderer, MeshFilter> <>h__TransparentIdentifier0) { }

		internal MeshRenderer <GenerateLODs>b__7_2(<>f__AnonymousType0<Renderer, MeshFilter> <>h__TransparentIdentifier0) { }

		internal bool <GenerateLODs>b__7_3(Renderer renderer) { }

		internal SkinnedMeshRenderer <GenerateLODs>b__7_4(Renderer renderer) { }

	}

	private struct RendererInfo
	{
		public string name; //Field offset: 0x0
		public bool isStatic; //Field offset: 0x8
		public bool isNewMesh; //Field offset: 0x9
		public Transform transform; //Field offset: 0x10
		public Mesh mesh; //Field offset: 0x18
		public Material[] materials; //Field offset: 0x20
		public Transform rootBone; //Field offset: 0x28
		public Transform[] bones; //Field offset: 0x30

	}

	public static readonly string LODParentGameObjectName; //Field offset: 0x0
	public static readonly string LODAssetDefaultParentPath; //Field offset: 0x8
	public static readonly string AssetsRootPath; //Field offset: 0x10
	public static readonly string LODAssetUserData; //Field offset: 0x18

	private static LODGenerator() { }

	private static void CollectChildRenderersForLOD(Transform transform, List<Renderer> resultRenderers) { }

	private static RendererInfo[] CombineSkinnedMeshes(Transform transform, int levelIndex, SkinnedMeshRenderer[] renderers) { }

	private static RendererInfo[] CombineStaticMeshes(Transform transform, int levelIndex, MeshRenderer[] renderers) { }

	private static void CreateBackup(GameObject gameObject, Renderer[] originalRenderers) { }

	private static Renderer CreateLevelRenderer(GameObject gameObject, int levelIndex, in LODLevel level, Transform levelTransform, int rendererIndex, in RendererInfo renderer, in SimplificationOptions simplificationOptions, string saveAssetsPath) { }

	private static SkinnedMeshRenderer CreateSkinnedLevelRenderer(string name, Transform parentTransform, Transform originalTransform, Mesh mesh, Material[] materials, Transform rootBone, Transform[] bones, in LODLevel level) { }

	private static MeshRenderer CreateStaticLevelRenderer(string name, Transform parentTransform, Transform originalTransform, Mesh mesh, Material[] materials, in LODLevel level) { }

	public static bool DestroyLODs(GameObject gameObject) { }

	public static bool DestroyLODs(LODGeneratorHelper generatorHelper) { }

	private static void DestroyObject(object obj) { }

	private static Transform FindBestRootBone(Transform transform, SkinnedMeshRenderer[] skinnedMeshRenderers) { }

	public static LODGroup GenerateLODs(GameObject gameObject, LODLevel[] levels, bool autoCollectRenderers, SimplificationOptions simplificationOptions) { }

	public static LODGroup GenerateLODs(GameObject gameObject, LODLevel[] levels, bool autoCollectRenderers, SimplificationOptions simplificationOptions, string saveAssetsPath) { }

	public static LODGroup GenerateLODs(LODGeneratorHelper generatorHelper) { }

	private static Renderer[] GetChildRenderersForLOD(GameObject gameObject) { }

	private static RendererInfo[] GetSkinnedRenderers(SkinnedMeshRenderer[] renderers) { }

	private static RendererInfo[] GetStaticRenderers(MeshRenderer[] renderers) { }

	private static void ParentAndOffsetTransform(Transform transform, Transform parentTransform, Transform originalTransform) { }

	private static void ParentAndResetTransform(Transform transform, Transform parentTransform) { }

	private static void RestoreBackup(GameObject gameObject) { }

	private static void SetupLevelRenderer(Renderer renderer, in LODLevel level) { }

	private static Mesh SimplifyMesh(Mesh mesh, float quality, in SimplificationOptions options) { }

	private static string ValidateSaveAssetsPath(string saveAssetsPath) { }

}

