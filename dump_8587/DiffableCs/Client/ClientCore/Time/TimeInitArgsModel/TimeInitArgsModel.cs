namespace ClientCore.Time.TimeInitArgsModel;

public class TimeInitArgsModel : ITimeInitArgsModel
{
	private bool _isSet; //Field offset: 0x10
	private long _serverRealTs; //Field offset: 0x18
	private long _serverTickStartTs; //Field offset: 0x20
	private long _serverTickIndex; //Field offset: 0x28
	private long _clientReceiveTs; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsInitialized>k__BackingField; //Field offset: 0x38

	public override long ClientReceiveTs
	{
		 get { } //Length: 5
	}

	public override bool HasArgs
	{
		 get { } //Length: 5
	}

	public override bool IsInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override long ServerRealTs
	{
		 get { } //Length: 5
	}

	public override long ServerTickIndex
	{
		 get { } //Length: 5
	}

	public override long ServerTickStartTs
	{
		 get { } //Length: 5
	}

	public TimeInitArgsModel() { }

	public override long get_ClientReceiveTs() { }

	public override bool get_HasArgs() { }

	[CompilerGenerated]
	public override bool get_IsInitialized() { }

	public override long get_ServerRealTs() { }

	public override long get_ServerTickIndex() { }

	public override long get_ServerTickStartTs() { }

	[CompilerGenerated]
	public override void set_IsInitialized(bool value) { }

	public override void SetArgs(long serverRealTs, long serverTickStartTs, long serverTickIndex, long clientReceiveTs) { }

	public override void Unset() { }

}

