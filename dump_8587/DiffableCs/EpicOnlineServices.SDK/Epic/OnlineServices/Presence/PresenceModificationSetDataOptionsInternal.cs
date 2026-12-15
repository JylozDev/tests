namespace Epic.OnlineServices.Presence;

internal struct PresenceModificationSetDataOptionsInternal : ISettable<PresenceModificationSetDataOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private int m_RecordsCount; //Field offset: 0x4
	private IntPtr m_Records; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref PresenceModificationSetDataOptions other) { }

}

