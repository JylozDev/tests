namespace UnityEngine.ResourceManagement.ResourceProviders;

[DisplayName("Cached File Provider")]
public class CachedFileProvider : ResourceProviderBase
{
	public class InternalOp
	{
		private CachedFileProvider m_Provider; //Field offset: 0x10
		private UnityWebRequestAsyncOperation m_RequestOperation; //Field offset: 0x18
		private WebRequestQueueOperation m_RequestQueueOperation; //Field offset: 0x20
		private ProvideHandle m_PI; //Field offset: 0x28
		private bool m_IgnoreFailures; //Field offset: 0x40
		private bool m_Complete; //Field offset: 0x41
		private int m_Timeout; //Field offset: 0x44
		private string m_CachePath; //Field offset: 0x48

		public InternalOp() { }

		[CompilerGenerated]
		private void <SendWebRequest>b__12_0(UnityWebRequestAsyncOperation asyncOperation) { }

		private float GetPercentComplete() { }

		private void RequestOperation_completed(AsyncOperation op) { }

		protected override void SendWebRequest(string remotePath, string cachePath) { }

		public void Start(ProvideHandle provideHandle, CachedFileProvider rawProvider) { }

		private bool WaitForCompletionHandler() { }

	}


	public CachedFileProvider() { }

	public virtual void Provide(ProvideHandle provideHandle) { }

}

