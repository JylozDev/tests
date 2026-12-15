namespace Epic.OnlineServices.Lobby;

internal struct LocalRTCOptionsInternal : ISettable<LocalRTCOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_Flags; //Field offset: 0x4
	private int m_UseManualAudioInput; //Field offset: 0x8
	private int m_UseManualAudioOutput; //Field offset: 0xC
	private int m_LocalAudioDeviceInputStartsMuted; //Field offset: 0x10
	private IntPtr m_Reserved; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref LocalRTCOptions other) { }

}

