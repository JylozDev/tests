namespace Epic.OnlineServices.Connect;

public struct LoginOptions
{
	[CompilerGenerated]
	private Nullable<Credentials> <Credentials>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Nullable<UserLoginInfo> <UserLoginInfo>k__BackingField; //Field offset: 0x18

	public Nullable<Credentials> Credentials
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 27
	}

	public Nullable<UserLoginInfo> UserLoginInfo
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 28
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Credentials> get_Credentials() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<UserLoginInfo> get_UserLoginInfo() { }

	[CompilerGenerated]
	public void set_Credentials(Nullable<Credentials> value) { }

	[CompilerGenerated]
	public void set_UserLoginInfo(Nullable<UserLoginInfo> value) { }

}

