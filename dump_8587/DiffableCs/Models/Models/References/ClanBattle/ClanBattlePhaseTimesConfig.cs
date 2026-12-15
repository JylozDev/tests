namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanBattlePhaseTimesConfig
{
	[CompilerGenerated]
	private readonly long <PreparationTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <ProcessTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <CompletionTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <TotalTime>k__BackingField; //Field offset: 0x28

	public long CompletionTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long PreparationTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ProcessTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long TotalTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattlePhaseTimesConfig(long preparationTime, long processTime, long completionTime) { }

	[CompilerGenerated]
	public long get_CompletionTime() { }

	[CompilerGenerated]
	public long get_PreparationTime() { }

	[CompilerGenerated]
	public long get_ProcessTime() { }

	[CompilerGenerated]
	public long get_TotalTime() { }

	public long GetPhaseDurationTime(ClanBattlePhaseDescription phase) { }

}

