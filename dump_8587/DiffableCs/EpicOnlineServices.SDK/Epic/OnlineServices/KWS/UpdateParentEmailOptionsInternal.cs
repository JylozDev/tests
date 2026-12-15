namespace Epic.OnlineServices.KWS;

internal struct UpdateParentEmailOptionsInternal : ISettable<UpdateParentEmailOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_ParentEmail; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref UpdateParentEmailOptions other) { }

}

