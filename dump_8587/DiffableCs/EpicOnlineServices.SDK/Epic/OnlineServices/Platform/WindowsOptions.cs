namespace Epic.OnlineServices.Platform;

public struct WindowsOptions
{
	[CompilerGenerated]
	private IntPtr <Reserved>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <ProductId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <SandboxId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ClientCredentials <ClientCredentials>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsServer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Utf8String <EncryptionKey>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Utf8String <OverrideCountryCode>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Utf8String <OverrideLocaleCode>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Utf8String <DeploymentId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private PlatformFlags <Flags>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Utf8String <CacheDirectory>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private uint <TickBudgetInMilliseconds>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private Nullable<WindowsRTCOptions> <RTCOptions>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private IntegratedPlatformOptionsContainer <IntegratedPlatformOptionsContainerHandle>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private IntPtr <SystemSpecificOptions>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Nullable<Double> <TaskNetworkTimeoutSeconds>k__BackingField; //Field offset: 0xA0

	public Utf8String CacheDirectory
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ClientCredentials ClientCredentials
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public Utf8String DeploymentId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String EncryptionKey
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PlatformFlags Flags
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public IntegratedPlatformOptionsContainer IntegratedPlatformOptionsContainerHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public bool IsServer
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String OverrideCountryCode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String OverrideLocaleCode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String ProductId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IntPtr Reserved
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Nullable<WindowsRTCOptions> RTCOptions
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 32
		[CompilerGenerated]
		 set { } //Length: 39
	}

	public Utf8String SandboxId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IntPtr SystemSpecificOptions
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Double> TaskNetworkTimeoutSeconds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public uint TickBudgetInMilliseconds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_CacheDirectory() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ClientCredentials get_ClientCredentials() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DeploymentId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_EncryptionKey() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PlatformFlags get_Flags() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntegratedPlatformOptionsContainer get_IntegratedPlatformOptionsContainerHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsServer() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_OverrideCountryCode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_OverrideLocaleCode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ProductId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_Reserved() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<WindowsRTCOptions> get_RTCOptions() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SandboxId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_SystemSpecificOptions() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Double> get_TaskNetworkTimeoutSeconds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_TickBudgetInMilliseconds() { }

	[CompilerGenerated]
	public void set_CacheDirectory(Utf8String value) { }

	[CompilerGenerated]
	public void set_ClientCredentials(ClientCredentials value) { }

	[CompilerGenerated]
	public void set_DeploymentId(Utf8String value) { }

	[CompilerGenerated]
	public void set_EncryptionKey(Utf8String value) { }

	[CompilerGenerated]
	public void set_Flags(PlatformFlags value) { }

	[CompilerGenerated]
	public void set_IntegratedPlatformOptionsContainerHandle(IntegratedPlatformOptionsContainer value) { }

	[CompilerGenerated]
	public void set_IsServer(bool value) { }

	[CompilerGenerated]
	public void set_OverrideCountryCode(Utf8String value) { }

	[CompilerGenerated]
	public void set_OverrideLocaleCode(Utf8String value) { }

	[CompilerGenerated]
	public void set_ProductId(Utf8String value) { }

	[CompilerGenerated]
	public void set_Reserved(IntPtr value) { }

	[CompilerGenerated]
	public void set_RTCOptions(Nullable<WindowsRTCOptions> value) { }

	[CompilerGenerated]
	public void set_SandboxId(Utf8String value) { }

	[CompilerGenerated]
	public void set_SystemSpecificOptions(IntPtr value) { }

	[CompilerGenerated]
	public void set_TaskNetworkTimeoutSeconds(Nullable<Double> value) { }

	[CompilerGenerated]
	public void set_TickBudgetInMilliseconds(uint value) { }

}

