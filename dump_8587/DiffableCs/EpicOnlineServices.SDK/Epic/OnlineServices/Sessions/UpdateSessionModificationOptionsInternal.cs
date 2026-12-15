namespace Epic.OnlineServices.Sessions;

internal struct UpdateSessionModificationOptionsInternal : ISettable<UpdateSessionModificationOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SessionName; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref UpdateSessionModificationOptions other) { }

}

