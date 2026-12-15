namespace Models.References.Ban;

[BinarySerializable]
public class ReportConfig
{
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <SendReportExpiringResource>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <PlayerReportCooldown>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <MaxPlayerReportsCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <SettlementNameReportCooldown>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <MaxSettlementNameReportsCount>k__BackingField; //Field offset: 0x30

	public int MaxPlayerReportsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxSettlementNameReportsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long PlayerReportCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ExpiringResourceDescription SendReportExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long SettlementNameReportCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReportConfig(ExpiringResourceDescription sendReportExpiringResource, long playerReportCooldown, int maxPlayerReportsCount, long settlementNameReportCooldown, int maxSettlementNameReportsCount) { }

	[CompilerGenerated]
	public int get_MaxPlayerReportsCount() { }

	[CompilerGenerated]
	public int get_MaxSettlementNameReportsCount() { }

	[CompilerGenerated]
	public long get_PlayerReportCooldown() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_SendReportExpiringResource() { }

	[CompilerGenerated]
	public long get_SettlementNameReportCooldown() { }

}

