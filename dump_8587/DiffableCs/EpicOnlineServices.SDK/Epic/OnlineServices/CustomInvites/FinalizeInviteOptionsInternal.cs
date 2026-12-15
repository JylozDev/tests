namespace Epic.OnlineServices.CustomInvites;

internal struct FinalizeInviteOptionsInternal : ISettable<FinalizeInviteOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_TargetUserId; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_CustomInviteId; //Field offset: 0x18
	private Result m_ProcessingResult; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref FinalizeInviteOptions other) { }

}

