namespace Epic.OnlineServices.RTCAdmin;

internal struct KickOptionsInternal : ISettable<KickOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_RoomName; //Field offset: 0x8
	private IntPtr m_TargetUserId; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref KickOptions other) { }

}

