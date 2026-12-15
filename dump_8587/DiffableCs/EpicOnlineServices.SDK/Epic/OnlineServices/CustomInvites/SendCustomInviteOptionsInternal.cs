namespace Epic.OnlineServices.CustomInvites;

internal struct SendCustomInviteOptionsInternal : ISettable<SendCustomInviteOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_TargetUserIds; //Field offset: 0x10
	private uint m_TargetUserIdsCount; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref SendCustomInviteOptions other) { }

}

