namespace Epic.OnlineServices.Platform;

internal struct WindowsRTCOptionsPlatformSpecificOptionsInternal : ISettable<WindowsRTCOptionsPlatformSpecificOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_XAudio29DllPath; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref WindowsRTCOptionsPlatformSpecificOptions other) { }

}

