namespace UnityEngine.InputSystem;

internal sealed class DeferBindingResolutionContext : IDisposable
{
	private int m_DeferredCount; //Field offset: 0x10
	public bool bindingsNeedResolving; //Field offset: 0x14

	public int deferredCount
	{
		 get { } //Length: 95
	}

	public DeferBindingResolutionContext() { }

	public void Acquire() { }

	public override void Dispose() { }

	private void ExecuteDeferredResolutionOfBindings() { }

	public int get_deferredCount() { }

	public void Release() { }

}

