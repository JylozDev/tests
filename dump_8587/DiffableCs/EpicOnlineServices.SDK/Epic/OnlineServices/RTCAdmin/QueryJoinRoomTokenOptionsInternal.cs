namespace Epic.OnlineServices.RTCAdmin;

internal struct QueryJoinRoomTokenOptionsInternal : ISettable<QueryJoinRoomTokenOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private IntPtr m_TargetUserIds; //Field offset: 0x18
	private uint m_TargetUserIdsCount; //Field offset: 0x20
	private IntPtr m_TargetUserIpAddresses; //Field offset: 0x28
	private uint m_TargetUserIpAddressesCount; //Field offset: 0x30

	public override void Dispose() { }

	public override void Set(ref QueryJoinRoomTokenOptions other) { }

}

