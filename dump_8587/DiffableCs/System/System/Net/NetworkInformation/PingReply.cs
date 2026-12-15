namespace System.Net.NetworkInformation;

public class PingReply
{
	private IPAddress address; //Field offset: 0x10
	private PingOptions options; //Field offset: 0x18
	private IPStatus ipStatus; //Field offset: 0x20
	private long rtt; //Field offset: 0x28
	private Byte[] buffer; //Field offset: 0x30

	public long RoundtripTime
	{
		 get { } //Length: 5
	}

	public IPStatus Status
	{
		 get { } //Length: 4
	}

	internal PingReply(IPAddress address, Byte[] buffer, PingOptions options, long roundtripTime, IPStatus status) { }

	public long get_RoundtripTime() { }

	public IPStatus get_Status() { }

}

