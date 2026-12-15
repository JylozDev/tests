namespace UnityEngine.ResourceManagement.AsyncOperations;

internal class GetDownloadSizeOperation : AsyncOperationBase<Int64>
{
	private IEnumerable<IResourceLocation> m_Locations; //Field offset: 0x98
	private bool m_Started; //Field offset: 0xA0

	public GetDownloadSizeOperation() { }

	private void Calculate() { }

	protected virtual void Execute() { }

	public void Init(IEnumerable<IResourceLocation> locations, ResourceManager resourceManager) { }

	protected virtual bool InvokeWaitForCompletion() { }

}

