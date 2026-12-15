namespace Epic.OnlineServices.AntiCheatCommon;

public struct RegisterEventParamDef
{
	[CompilerGenerated]
	private Utf8String <ParamName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private AntiCheatCommonEventParamType <ParamType>k__BackingField; //Field offset: 0x8

	public Utf8String ParamName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AntiCheatCommonEventParamType ParamType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ParamName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonEventParamType get_ParamType() { }

	[CompilerGenerated]
	public void set_ParamName(Utf8String value) { }

	[CompilerGenerated]
	public void set_ParamType(AntiCheatCommonEventParamType value) { }

}

