namespace Epic.OnlineServices.Platform;

internal struct WindowsOptionsInternal : ISettable<WindowsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Reserved; //Field offset: 0x8
	private IntPtr m_ProductId; //Field offset: 0x10
	private IntPtr m_SandboxId; //Field offset: 0x18
	private ClientCredentialsInternal m_ClientCredentials; //Field offset: 0x20
	private int m_IsServer; //Field offset: 0x30
	private IntPtr m_EncryptionKey; //Field offset: 0x38
	private IntPtr m_OverrideCountryCode; //Field offset: 0x40
	private IntPtr m_OverrideLocaleCode; //Field offset: 0x48
	private IntPtr m_DeploymentId; //Field offset: 0x50
	private PlatformFlags m_Flags; //Field offset: 0x58
	private IntPtr m_CacheDirectory; //Field offset: 0x60
	private uint m_TickBudgetInMilliseconds; //Field offset: 0x68
	private IntPtr m_RTCOptions; //Field offset: 0x70
	private IntPtr m_IntegratedPlatformOptionsContainerHandle; //Field offset: 0x78
	private IntPtr m_SystemSpecificOptions; //Field offset: 0x80
	private IntPtr m_TaskNetworkTimeoutSeconds; //Field offset: 0x88

	public override void Dispose() { }

	public override void Set(ref WindowsOptions other) { }

}

