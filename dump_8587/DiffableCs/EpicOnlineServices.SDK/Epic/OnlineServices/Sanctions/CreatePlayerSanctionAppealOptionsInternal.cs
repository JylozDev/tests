namespace Epic.OnlineServices.Sanctions;

internal struct CreatePlayerSanctionAppealOptionsInternal : ISettable<CreatePlayerSanctionAppealOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private SanctionAppealReason m_Reason; //Field offset: 0x10
	private IntPtr m_ReferenceId; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref CreatePlayerSanctionAppealOptions other) { }

}

