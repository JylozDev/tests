namespace UnityEngine.ResourceManagement.ResourceProviders;

public class AssetBundleResource : IAssetBundleResource, IUpdateReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UnityWebRequestResult, Boolean> <>9__65_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__65_0(UnityWebRequestResult x) { }

	}

	public enum CacheStatus : int
	{
		Unknown = 0,
		Cached = 1,
		NotCached = 2,
	}

	internal enum LoadType : int
	{
		None = 0,
		Local = 1,
		Web = 2,
	}

	private const int k_WaitForWebRequestMainThreadSleep = 1; //Field offset: 0x0
	private AssetBundle m_AssetBundle; //Field offset: 0x10
	private AsyncOperation m_RequestOperation; //Field offset: 0x18
	internal WebRequestQueueOperation m_WebRequestQueueOperation; //Field offset: 0x20
	internal ProvideHandle m_ProvideHandle; //Field offset: 0x28
	internal AssetBundleRequestOptions m_Options; //Field offset: 0x40
	internal CacheStatus m_CacheStatus; //Field offset: 0x48
	private bool m_RequestCompletedCallbackCalled; //Field offset: 0x4C
	private int m_Retries; //Field offset: 0x50
	private BundleSource m_Source; //Field offset: 0x54
	private long m_BytesToDownload; //Field offset: 0x58
	private long m_DownloadedBytes; //Field offset: 0x60
	internal bool m_Completed; //Field offset: 0x68
	private AssetBundleUnloadOperation m_UnloadOperation; //Field offset: 0x70
	internal string m_TransformedInternalId; //Field offset: 0x78
	private AssetBundleRequest m_PreloadRequest; //Field offset: 0x80
	private bool m_PreloadCompleted; //Field offset: 0x88
	private ulong m_LastDownloadedByteCount; //Field offset: 0x90
	private float m_TimeoutTimer; //Field offset: 0x98
	private int m_TimeoutOverFrames; //Field offset: 0x9C
	internal bool m_DownloadOnly; //Field offset: 0xA0
	private int m_LastFrameCount; //Field offset: 0xA4
	private float m_TimeSecSinceLastUpdate; //Field offset: 0xA8
	internal Func<UnityWebRequestResult, Boolean> m_RequestRetryCallback; //Field offset: 0xB0
	internal AssetBundleProvider m_AssetBundleProvider; //Field offset: 0xB8
	internal string m_InternalId; //Field offset: 0xC0
	internal LoadType m_LoadType; //Field offset: 0xC8
	internal bool m_CanSkipWebDownload; //Field offset: 0xCC
	private Action<AssetBundleResource> m_CompletionCallbacks; //Field offset: 0xD0

	internal long BytesToDownload
	{
		internal get { } //Length: 156
	}

	private bool HasTimedOut
	{
		private get { } //Length: 46
	}

	public AssetBundleResource() { }

	[CompilerGenerated]
	private void <AddBeginWebRequestHandler>b__58_0(UnityWebRequestAsyncOperation asyncOp) { }

	[CompilerGenerated]
	private void <GetAssetPreloadRequest>b__44_0(AsyncOperation operation) { }

	internal void AddBeginWebRequestHandler(WebRequestQueueOperation webRequestQueueOperation) { }

	private void AddCallbackInvokeIfDone(AsyncOperation operation, Action<AsyncOperation> callback) { }

	internal void AddCompletionCallback(Action<AssetBundleResource> callback) { }

	private void BeginOperation() { }

	private void BeginWebRequestOperation(AsyncOperation asyncOp) { }

	private void CompleteBundleLoad(AssetBundle bundle) { }

	private void CompleteOperation(AssetBundleResource result, bool success, Exception exception) { }

	internal UnityWebRequest CreateWebRequest(IResourceLocation loc) { }

	internal UnityWebRequest CreateWebRequest(string url) { }

	internal WebRequestQueueOperation EnqueueWebRequest(string internalId) { }

	internal long get_BytesToDownload() { }

	private bool get_HasTimedOut() { }

	public override AssetBundle GetAssetBundle() { }

	public AssetBundleRequest GetAssetPreloadRequest() { }

	internal static CacheStatus GetCacheStatus(AssetBundleRequestOptions options) { }

	private DownloadStatus GetDownloadStatus() { }

	public static void GetLoadInfo(ProvideHandle handle, out LoadType loadType, out string path) { }

	internal static void GetLoadInfo(IResourceLocation location, ResourceManager resourceManager, out LoadType loadType, out string path) { }

	internal void InitializeForProvide(IResourceLocation location, ResourceManager resourceManager) { }

	private void InvokeCompletionCallbacks() { }

	internal bool IsCached() { }

	internal bool IsWebDownload() { }

	private void LoadLocalBundle() { }

	private void LocalRequestOperationCompleted(AsyncOperation op) { }

	private void OnUnloadOperationComplete(AsyncOperation op) { }

	private float PercentComplete() { }

	public void Start(ProvideHandle provideHandle, AssetBundleUnloadOperation unloadOp, Func<UnityWebRequestResult, Boolean> requestRetryCallback) { }

	internal void Start(ProvideHandle provideHandle, AssetBundleUnloadOperation unloadOp, Func<UnityWebRequestResult, Boolean> requestRetryCallback, AssetBundleProvider assetBundleProvider) { }

	public bool Unload(out AssetBundleUnloadOperation unloadOp) { }

	public override void Update(float unscaledDeltaTime) { }

	private bool WaitForCompletionHandler() { }

	private void WebRequestOperationCompleted(AsyncOperation op) { }

}

