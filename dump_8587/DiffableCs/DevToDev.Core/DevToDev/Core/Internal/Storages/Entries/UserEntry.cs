namespace DevToDev.Core.Internal.Storages.Entries;

internal class UserEntry : DbModel
{
	[CompilerGenerated]
	private bool <IsBalanceSent>k__BackingField; //Field offset: 0x30

	public long CrossPlatformDevtodevId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public string CrossPlatformId
	{
		 get { } //Length: 63
		 set { } //Length: 136
	}

	public long DevtodevId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public long DevtodevIdTimestamp
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public bool IsBalanceSent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsDefault
	{
		 get { } //Length: 63
		 set { } //Length: 165
	}

	public bool IsLevelResourcesSuspended
	{
		 get { } //Length: 63
		 set { } //Length: 165
	}

	public long LastBackground
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public long LastForeground
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public long Level
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public string PreviousCrossPlatformId
	{
		 get { } //Length: 63
		 set { } //Length: 136
	}

	public long ProjectId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public bool Registered
	{
		 get { } //Length: 63
		 set { } //Length: 165
	}

	public long SessionId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public UserEntry() { }

	public long get_CrossPlatformDevtodevId() { }

	public string get_CrossPlatformId() { }

	public long get_DevtodevId() { }

	public long get_DevtodevIdTimestamp() { }

	[CompilerGenerated]
	public bool get_IsBalanceSent() { }

	public bool get_IsDefault() { }

	public bool get_IsLevelResourcesSuspended() { }

	public long get_LastBackground() { }

	public long get_LastForeground() { }

	public long get_Level() { }

	public string get_PreviousCrossPlatformId() { }

	public long get_ProjectId() { }

	public bool get_Registered() { }

	public long get_SessionId() { }

	public void set_CrossPlatformDevtodevId(long value) { }

	public void set_CrossPlatformId(string value) { }

	public void set_DevtodevId(long value) { }

	public void set_DevtodevIdTimestamp(long value) { }

	[CompilerGenerated]
	public void set_IsBalanceSent(bool value) { }

	public void set_IsDefault(bool value) { }

	public void set_IsLevelResourcesSuspended(bool value) { }

	public void set_LastBackground(long value) { }

	public void set_LastForeground(long value) { }

	public void set_Level(long value) { }

	public void set_PreviousCrossPlatformId(string value) { }

	public void set_ProjectId(long value) { }

	public void set_Registered(bool value) { }

	public void set_SessionId(long value) { }

}

