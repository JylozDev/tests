namespace Epic.OnlineServices.Presence;

internal struct PresenceModificationDataRecordIdInternal : ISettable<PresenceModificationDataRecordId>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Key; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref PresenceModificationDataRecordId other) { }

}

