namespace Epic.OnlineServices.Sessions;

internal struct UnregisterPlayersOptionsInternal : ISettable<UnregisterPlayersOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SessionName; //Field offset: 0x8
	private IntPtr m_PlayersToUnregister; //Field offset: 0x10
	private uint m_PlayersToUnregisterCount; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref UnregisterPlayersOptions other) { }

}

