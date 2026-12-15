namespace Epic.OnlineServices.Presence;

internal struct PresenceModificationSetStatusOptionsInternal : ISettable<PresenceModificationSetStatusOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private Status m_Status; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref PresenceModificationSetStatusOptions other) { }

}

