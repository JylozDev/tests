namespace Epic.OnlineServices.IntegratedPlatform;

internal struct WindowsSteamOptionsInitOptionsInternal : ISettable<WindowsSteamOptionsInitOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_OverrideLibraryPath; //Field offset: 0x8
	private uint m_SteamMajorVersion; //Field offset: 0x10
	private uint m_SteamMinorVersion; //Field offset: 0x14
	private IntPtr m_SteamApiInterfaceVersionsArray; //Field offset: 0x18
	private uint m_SteamApiInterfaceVersionsArrayBytes; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref WindowsSteamOptionsInitOptions other) { }

}

