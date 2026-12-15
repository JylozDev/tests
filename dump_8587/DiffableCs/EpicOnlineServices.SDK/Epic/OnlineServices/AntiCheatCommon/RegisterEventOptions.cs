namespace Epic.OnlineServices.AntiCheatCommon;

public struct RegisterEventOptions
{
	[CompilerGenerated]
	private uint <EventId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <EventName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private AntiCheatCommonEventType <EventType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private RegisterEventParamDef[] <ParamDefs>k__BackingField; //Field offset: 0x18

	public uint EventId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public Utf8String EventName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AntiCheatCommonEventType EventType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RegisterEventParamDef[] ParamDefs
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_EventId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_EventName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonEventType get_EventType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public RegisterEventParamDef[] get_ParamDefs() { }

	[CompilerGenerated]
	public void set_EventId(uint value) { }

	[CompilerGenerated]
	public void set_EventName(Utf8String value) { }

	[CompilerGenerated]
	public void set_EventType(AntiCheatCommonEventType value) { }

	[CompilerGenerated]
	public void set_ParamDefs(RegisterEventParamDef[] value) { }

}

