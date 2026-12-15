namespace Epic.OnlineServices.RTCAudio;

internal struct RegisterPlatformAudioUserOptionsInternal : ISettable<RegisterPlatformAudioUserOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref RegisterPlatformAudioUserOptions other) { }

}

