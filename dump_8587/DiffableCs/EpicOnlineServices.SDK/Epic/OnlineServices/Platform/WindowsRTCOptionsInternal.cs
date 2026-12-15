namespace Epic.OnlineServices.Platform;

internal struct WindowsRTCOptionsInternal : ISettable<WindowsRTCOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_PlatformSpecificOptions; //Field offset: 0x8
	private RTCBackgroundMode m_BackgroundMode; //Field offset: 0x10
	private IntPtr m_Reserved; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref WindowsRTCOptions other) { }

}

