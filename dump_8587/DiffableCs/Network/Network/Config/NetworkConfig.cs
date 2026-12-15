namespace Network.Config;

public class NetworkConfig
{
	[CompilerGenerated]
	private readonly TimeSpan <HttpTimeout>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TimeSpan <NetworkPeerTimeout>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TimeSpan <AuthTokenAttemptDelay>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TimeSpan <SteamAuthTicketTimeout>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TimeSpan <DnsTimeout>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <DnsAttemptsCount>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly TimeSpan <DnsAttemptDelay>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TimeSpan <HostStopTimeout>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly int <UdpDefaultPing>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <UdpMaxConnections>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly int <UdpReceiveBufferSize>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly int <UdpSendBufferSize>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private readonly TimeSpan <UdpUpdateTime>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly TimeSpan <UdpTimeoutMinimum>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly TimeSpan <UdpTimeoutMaximum>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly TimeSpan <UdpThrottleInterval>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TimeSpan <NonBattleUdpPingInterval>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly TimeSpan <BattleUdpPingInterval>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly bool <UdpIsChecksumEnabled>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly bool <UdpIsCompressionEnabled>k__BackingField; //Field offset: 0x91
	[CompilerGenerated]
	private readonly bool <UdpIsStatisticEnabled>k__BackingField; //Field offset: 0x92
	[CompilerGenerated]
	private readonly TimeSpan <UdpStatisticUpdateTime>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly int <GameRequestAttemptsCount>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly TimeSpan <GameRequestAttemptDelay>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly int <UdpConnectAttemptsCount>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly TimeSpan <UdpConnectAttemptDelay>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly TimeSpan <UdpUnstableDirectConnectionTime>k__BackingField; //Field offset: 0xC0

	public TimeSpan AuthTokenAttemptDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeSpan BattleUdpPingInterval
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimeSpan DnsAttemptDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int DnsAttemptsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public TimeSpan DnsTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeSpan GameRequestAttemptDelay
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int GameRequestAttemptsCount
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public TimeSpan HostStopTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeSpan HttpTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeSpan NetworkPeerTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeSpan NonBattleUdpPingInterval
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimeSpan SteamAuthTicketTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeSpan UdpConnectAttemptDelay
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int UdpConnectAttemptsCount
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int UdpDefaultPing
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool UdpIsChecksumEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool UdpIsCompressionEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool UdpIsStatisticEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int UdpMaxConnections
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int UdpReceiveBufferSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int UdpSendBufferSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public TimeSpan UdpStatisticUpdateTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimeSpan UdpThrottleInterval
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeSpan UdpTimeoutMaximum
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeSpan UdpTimeoutMinimum
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeSpan UdpUnstableDirectConnectionTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimeSpan UdpUpdateTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public NetworkConfig() { }

	[CompilerGenerated]
	public TimeSpan get_AuthTokenAttemptDelay() { }

	[CompilerGenerated]
	public TimeSpan get_BattleUdpPingInterval() { }

	[CompilerGenerated]
	public TimeSpan get_DnsAttemptDelay() { }

	[CompilerGenerated]
	public int get_DnsAttemptsCount() { }

	[CompilerGenerated]
	public TimeSpan get_DnsTimeout() { }

	[CompilerGenerated]
	public TimeSpan get_GameRequestAttemptDelay() { }

	[CompilerGenerated]
	public int get_GameRequestAttemptsCount() { }

	[CompilerGenerated]
	public TimeSpan get_HostStopTimeout() { }

	[CompilerGenerated]
	public TimeSpan get_HttpTimeout() { }

	[CompilerGenerated]
	public TimeSpan get_NetworkPeerTimeout() { }

	[CompilerGenerated]
	public TimeSpan get_NonBattleUdpPingInterval() { }

	[CompilerGenerated]
	public TimeSpan get_SteamAuthTicketTimeout() { }

	[CompilerGenerated]
	public TimeSpan get_UdpConnectAttemptDelay() { }

	[CompilerGenerated]
	public int get_UdpConnectAttemptsCount() { }

	[CompilerGenerated]
	public int get_UdpDefaultPing() { }

	[CompilerGenerated]
	public bool get_UdpIsChecksumEnabled() { }

	[CompilerGenerated]
	public bool get_UdpIsCompressionEnabled() { }

	[CompilerGenerated]
	public bool get_UdpIsStatisticEnabled() { }

	[CompilerGenerated]
	public int get_UdpMaxConnections() { }

	[CompilerGenerated]
	public int get_UdpReceiveBufferSize() { }

	[CompilerGenerated]
	public int get_UdpSendBufferSize() { }

	[CompilerGenerated]
	public TimeSpan get_UdpStatisticUpdateTime() { }

	[CompilerGenerated]
	public TimeSpan get_UdpThrottleInterval() { }

	[CompilerGenerated]
	public TimeSpan get_UdpTimeoutMaximum() { }

	[CompilerGenerated]
	public TimeSpan get_UdpTimeoutMinimum() { }

	[CompilerGenerated]
	public TimeSpan get_UdpUnstableDirectConnectionTime() { }

	[CompilerGenerated]
	public TimeSpan get_UdpUpdateTime() { }

}

