namespace Epic.OnlineServices.Auth;

public struct LoginOptions
{
	[CompilerGenerated]
	private Nullable<Credentials> <Credentials>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private AuthScopeFlags <ScopeFlags>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private LoginFlags <LoginFlags>k__BackingField; //Field offset: 0x38

	public Nullable<Credentials> Credentials
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 26
		[CompilerGenerated]
		 set { } //Length: 33
	}

	public LoginFlags LoginFlags
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public AuthScopeFlags ScopeFlags
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Credentials> get_Credentials() { }

	[CompilerGenerated]
	[IsReadOnly]
	public LoginFlags get_LoginFlags() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AuthScopeFlags get_ScopeFlags() { }

	[CompilerGenerated]
	public void set_Credentials(Nullable<Credentials> value) { }

	[CompilerGenerated]
	public void set_LoginFlags(LoginFlags value) { }

	[CompilerGenerated]
	public void set_ScopeFlags(AuthScopeFlags value) { }

}

