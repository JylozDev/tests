namespace ClientCore.ReplicationDebug;

public class DebugBattleReplicationModel
{
	[CompilerGenerated]
	private bool <IsDataDebugEnabled>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ReplicationSequencesModel <DataSequences>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsPacketsDebugEnabled>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReplicationSequencesModel <PacketsSequences>k__BackingField; //Field offset: 0x28

	public ReplicationSequencesModel DataSequences
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsDataDebugEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsPacketsDebugEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ReplicationSequencesModel PacketsSequences
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DebugBattleReplicationModel(bool isDataDebugEnabled = false, bool isPacketsDebugEnabled = false) { }

	[CompilerGenerated]
	public ReplicationSequencesModel get_DataSequences() { }

	[CompilerGenerated]
	public bool get_IsDataDebugEnabled() { }

	[CompilerGenerated]
	public bool get_IsPacketsDebugEnabled() { }

	[CompilerGenerated]
	public ReplicationSequencesModel get_PacketsSequences() { }

	[CompilerGenerated]
	public void set_IsDataDebugEnabled(bool value) { }

	[CompilerGenerated]
	public void set_IsPacketsDebugEnabled(bool value) { }

}

