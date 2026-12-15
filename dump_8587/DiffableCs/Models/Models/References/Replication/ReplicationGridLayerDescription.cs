namespace Models.References.Replication;

[BinarySerializable]
public class ReplicationGridLayerDescription
{
	[CompilerGenerated]
	private readonly int <CellSize>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <StartReplicationRadius>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <StopReplicationRadius>k__BackingField; //Field offset: 0x18

	public int CellSize
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int StartReplicationRadius
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int StopReplicationRadius
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ReplicationGridLayerDescription(int cellSize, int startReplicationRadius, int stopReplicationRadius) { }

	[CompilerGenerated]
	public int get_CellSize() { }

	[CompilerGenerated]
	public int get_StartReplicationRadius() { }

	[CompilerGenerated]
	public int get_StopReplicationRadius() { }

}

