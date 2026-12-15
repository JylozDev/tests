namespace Epic.OnlineServices.Sessions;

internal struct UpdateSessionOptionsInternal : ISettable<UpdateSessionOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SessionModificationHandle; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref UpdateSessionOptions other) { }

}

