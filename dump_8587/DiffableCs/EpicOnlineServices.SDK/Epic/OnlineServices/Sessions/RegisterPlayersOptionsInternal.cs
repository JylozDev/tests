namespace Epic.OnlineServices.Sessions;

internal struct RegisterPlayersOptionsInternal : ISettable<RegisterPlayersOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SessionName; //Field offset: 0x8
	private IntPtr m_PlayersToRegister; //Field offset: 0x10
	private uint m_PlayersToRegisterCount; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref RegisterPlayersOptions other) { }

}

