namespace Epic.OnlineServices.IntegratedPlatform;

internal struct WindowsSteamOptionsInternal : ISettable<WindowsSteamOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Type; //Field offset: 0x8
	private IntegratedPlatformManagementFlags m_Flags; //Field offset: 0x10
	private IntPtr m_InitOptions; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref WindowsSteamOptions other) { }

}

