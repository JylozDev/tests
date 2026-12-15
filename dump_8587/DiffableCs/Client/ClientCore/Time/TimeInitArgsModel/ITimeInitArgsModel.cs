namespace ClientCore.Time.TimeInitArgsModel;

public interface ITimeInitArgsModel
{

	public long ClientReceiveTs
	{
		 get { } //Length: 0
	}

	public bool HasArgs
	{
		 get { } //Length: 0
	}

	public bool IsInitialized
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public long ServerRealTs
	{
		 get { } //Length: 0
	}

	public long ServerTickIndex
	{
		 get { } //Length: 0
	}

	public long ServerTickStartTs
	{
		 get { } //Length: 0
	}

	public long get_ClientReceiveTs() { }

	public bool get_HasArgs() { }

	public bool get_IsInitialized() { }

	public long get_ServerRealTs() { }

	public long get_ServerTickIndex() { }

	public long get_ServerTickStartTs() { }

	public void set_IsInitialized(bool value) { }

	public void SetArgs(long serverRealTs, long serverTickStartTs, long serverTickIndex, long clientReceiveTs) { }

	public void Unset() { }

}

