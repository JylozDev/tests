namespace Game.Global.EpicOnlineServices;

public class EosUserToken
{
	[CompilerGenerated]
	private IdToken <IdToken>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <ProductUserIdString>k__BackingField; //Field offset: 0x20
	private bool _isSyncedWithServer; //Field offset: 0x28

	public private IdToken IdToken
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 18
	}

	public string JsonWebToken
	{
		 get { } //Length: 94
	}

	public ProductUserId ProductUserId
	{
		 get { } //Length: 5
	}

	public private string ProductUserIdString
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public EosUserToken() { }

	public void Confirm() { }

	[CompilerGenerated]
	public IdToken get_IdToken() { }

	public string get_JsonWebToken() { }

	public ProductUserId get_ProductUserId() { }

	[CompilerGenerated]
	public string get_ProductUserIdString() { }

	public bool IsSyncedWithServer(string serverProductUserId) { }

	public void Set(IdToken idToken) { }

	[CompilerGenerated]
	private void set_IdToken(IdToken value) { }

	[CompilerGenerated]
	private void set_ProductUserIdString(string value) { }

}

