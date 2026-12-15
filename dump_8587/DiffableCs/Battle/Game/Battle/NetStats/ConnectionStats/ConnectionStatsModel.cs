namespace Game.Battle.NetStats.ConnectionStats;

public class ConnectionStatsModel
{
	public readonly int MaxCount; //Field offset: 0x10
	public readonly int MaxValue; //Field offset: 0x14
	[CompilerGenerated]
	private readonly LinkedList<ConnectionState> <States>k__BackingField; //Field offset: 0x18

	public LinkedList<ConnectionState> States
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ConnectionStatsModel() { }

	public void AddState(ConnectionState state) { }

	public void Clear() { }

	[CompilerGenerated]
	public LinkedList<ConnectionState> get_States() { }

}

