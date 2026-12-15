namespace Epic.OnlineServices.AntiCheatCommon;

public struct LogGameRoundStartOptions
{
	[CompilerGenerated]
	private Utf8String <SessionIdentifier>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <LevelName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <ModeName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private uint <RoundTimeSeconds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private AntiCheatCommonGameRoundCompetitionType <CompetitionType>k__BackingField; //Field offset: 0x1C

	public AntiCheatCommonGameRoundCompetitionType CompetitionType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String LevelName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String ModeName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint RoundTimeSeconds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String SessionIdentifier
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonGameRoundCompetitionType get_CompetitionType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_LevelName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ModeName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_RoundTimeSeconds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_SessionIdentifier() { }

	[CompilerGenerated]
	public void set_CompetitionType(AntiCheatCommonGameRoundCompetitionType value) { }

	[CompilerGenerated]
	public void set_LevelName(Utf8String value) { }

	[CompilerGenerated]
	public void set_ModeName(Utf8String value) { }

	[CompilerGenerated]
	public void set_RoundTimeSeconds(uint value) { }

	[CompilerGenerated]
	public void set_SessionIdentifier(Utf8String value) { }

}

