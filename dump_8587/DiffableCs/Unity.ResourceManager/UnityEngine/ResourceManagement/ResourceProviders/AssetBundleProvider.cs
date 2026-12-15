namespace UnityEngine.ResourceManagement.ResourceProviders;

[DisplayName("AssetBundle Provider")]
public class AssetBundleProvider : ResourceProviderBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public ProvideHandle providerInterface; //Field offset: 0x10
		public AssetBundleProvider <>4__this; //Field offset: 0x28

		public <>c__DisplayClass14_0() { }

		internal void <Provide>b__0(AssetBundleResource completedResource) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public IResourceLocation location; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal void <Release>b__0(AsyncOperation op) { }

	}

	internal static Dictionary<String, AssetBundleUnloadOperation> m_UnloadingBundles; //Field offset: 0x0
	internal static Dictionary<String, AssetBundleResource> m_LoadingRemoteBundles; //Field offset: 0x8

	internal static int AssetBundleCount
	{
		internal get { } //Length: 108
	}

	internal static Dictionary<String, AssetBundleResource> LoadingRemoteBundles
	{
		internal get { } //Length: 79
		internal set { } //Length: 110
	}

	internal static int UnloadingAssetBundleCount
	{
		internal get { } //Length: 111
	}

	protected internal static Dictionary<String, AssetBundleUnloadOperation> UnloadingBundles
	{
		private get { } //Length: 78
		internal set { } //Length: 105
	}

	private static AssetBundleProvider() { }

	public AssetBundleProvider() { }

	internal override IOperationCacheKey CreateCacheKeyForLocation(ResourceManager rm, IResourceLocation location, Type desiredType) { }

	internal static int get_AssetBundleCount() { }

	internal static Dictionary<String, AssetBundleResource> get_LoadingRemoteBundles() { }

	internal static int get_UnloadingAssetBundleCount() { }

	protected private static Dictionary<String, AssetBundleUnloadOperation> get_UnloadingBundles() { }

	public virtual Type GetDefaultType(IResourceLocation location) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void Init() { }

	public virtual void Provide(ProvideHandle providerInterface) { }

	public virtual void Release(IResourceLocation location, object asset) { }

	internal void RemoveLoadRemoteBundle(string internalId, AssetBundleResource resource) { }

	internal static void set_LoadingRemoteBundles(Dictionary<String, AssetBundleResource> value) { }

	internal static void set_UnloadingBundles(Dictionary<String, AssetBundleUnloadOperation> value) { }

	public override bool ShouldRetryDownloadError(UnityWebRequestResult uwrResult) { }

	internal static void WaitForAllUnloadingBundlesToComplete() { }

}

