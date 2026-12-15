namespace Models.References.Battle;

[BinarySerializable]
public class BattleWorldConfig
{
	[CompilerGenerated]
	private readonly long <DeadCharacterLeaveDelay>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <ArrestFinishedCharacterLeaveDelay>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <DeadCharacterRespawnDelay>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <SnapshotsHistorySize>k__BackingField; //Field offset: 0x28

	public long ArrestFinishedCharacterLeaveDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long DeadCharacterLeaveDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long DeadCharacterRespawnDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int SnapshotsHistorySize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public BattleWorldConfig(long deadCharacterLeaveDelay, long arrestFinishedCharacterLeaveDelay, long deadCharacterRespawnDelay, int snapshotsHistorySize) { }

	[CompilerGenerated]
	public long get_ArrestFinishedCharacterLeaveDelay() { }

	[CompilerGenerated]
	public long get_DeadCharacterLeaveDelay() { }

	[CompilerGenerated]
	public long get_DeadCharacterRespawnDelay() { }

	[CompilerGenerated]
	public int get_SnapshotsHistorySize() { }

}

