namespace Epic.OnlineServices.IntegratedPlatform;

public struct WindowsSteamOptions
{
	[CompilerGenerated]
	private Utf8String <Type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IntegratedPlatformManagementFlags <Flags>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Nullable<WindowsSteamOptionsInitOptions> <InitOptions>k__BackingField; //Field offset: 0x10

	public IntegratedPlatformManagementFlags Flags
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Nullable<WindowsSteamOptionsInitOptions> InitOptions
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 29
		[CompilerGenerated]
		 set { } //Length: 36
	}

	public Utf8String Type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public IntegratedPlatformManagementFlags get_Flags() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<WindowsSteamOptionsInitOptions> get_InitOptions() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Type() { }

	[CompilerGenerated]
	public void set_Flags(IntegratedPlatformManagementFlags value) { }

	[CompilerGenerated]
	public void set_InitOptions(Nullable<WindowsSteamOptionsInitOptions> value) { }

	[CompilerGenerated]
	public void set_Type(Utf8String value) { }

}

