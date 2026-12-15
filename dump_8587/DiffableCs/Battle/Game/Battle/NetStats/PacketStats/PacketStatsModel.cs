namespace Game.Battle.NetStats.PacketStats;

public class PacketStatsModel
{
	private const long _statisticsPeriod = 7000; //Field offset: 0x0
	private const long StatisticPeriodMs = 60000; //Field offset: 0x0
	public readonly int MaxCount; //Field offset: 0x10
	public readonly int MaxValue; //Field offset: 0x14
	[CompilerGenerated]
	private readonly LinkedList<FramePacketsModel> <Packets>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <LastInitPacketSize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IAverageValue <NotificationPackets>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IAverageValue <UpdateDiffPackets>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IAverageValue <UpdateWholePackets>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly RateValue <ExtrapolateCount>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly RateValue <DebugExtrapolateCount>k__BackingField; //Field offset: 0x48

	public RateValue DebugExtrapolateCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RateValue ExtrapolateCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int LastInitPacketSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IAverageValue NotificationPackets
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LinkedList<FramePacketsModel> Packets
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IAverageValue UpdateDiffPackets
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IAverageValue UpdateWholePackets
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PacketStatsModel(INow now) { }

	public void Add(NetworkStatsPacketType networkStatsPacketType, int size) { }

	[CompilerGenerated]
	public RateValue get_DebugExtrapolateCount() { }

	[CompilerGenerated]
	public RateValue get_ExtrapolateCount() { }

	[CompilerGenerated]
	public int get_LastInitPacketSize() { }

	[CompilerGenerated]
	public IAverageValue get_NotificationPackets() { }

	[CompilerGenerated]
	public LinkedList<FramePacketsModel> get_Packets() { }

	[CompilerGenerated]
	public IAverageValue get_UpdateDiffPackets() { }

	[CompilerGenerated]
	public IAverageValue get_UpdateWholePackets() { }

	[CompilerGenerated]
	public void set_LastInitPacketSize(int value) { }

	public void SetNextFrame() { }

}

