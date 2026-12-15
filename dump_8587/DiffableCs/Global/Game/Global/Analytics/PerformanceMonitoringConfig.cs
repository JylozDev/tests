namespace Game.Global.Analytics;

public static class PerformanceMonitoringConfig
{
	[CompilerGenerated]
	private static readonly TimeSpan <UserNetworkWindow>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly TimeSpan <RegionUserNetworkWindow>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly TimeSpan <BattleNetworkWindow>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly TimeSpan <NetworkSampleInterval>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly TimeSpan <AggregateWindowSeconds>k__BackingField; //Field offset: 0x20

	public static TimeSpan AggregateWindowSeconds
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static TimeSpan BattleNetworkWindow
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static int FramesCountSendEvent
	{
		 get { } //Length: 6
	}

	public static int MaxBatchRecordsCount
	{
		 get { } //Length: 6
	}

	public static TimeSpan NetworkSampleInterval
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static TimeSpan RegionUserNetworkWindow
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static float SessionProbability
	{
		 get { } //Length: 9
	}

	public static TimeSpan UserNetworkWindow
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	private static PerformanceMonitoringConfig() { }

	[CompilerGenerated]
	public static TimeSpan get_AggregateWindowSeconds() { }

	[CompilerGenerated]
	public static TimeSpan get_BattleNetworkWindow() { }

	public static int get_FramesCountSendEvent() { }

	public static int get_MaxBatchRecordsCount() { }

	[CompilerGenerated]
	public static TimeSpan get_NetworkSampleInterval() { }

	[CompilerGenerated]
	public static TimeSpan get_RegionUserNetworkWindow() { }

	public static float get_SessionProbability() { }

	[CompilerGenerated]
	public static TimeSpan get_UserNetworkWindow() { }

}

