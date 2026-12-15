namespace Models.Data;

public class UserClientData : CompositeData
{
	[CompilerGenerated]
	private readonly UserCommonPartData <CommonPart>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly UserClientPartData <ClientPart>k__BackingField; //Field offset: 0x28

	public UserClientPartData ClientPart
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UserCommonPartData CommonPart
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UserClientData() { }

	public UserClientData(UserCommonPartData commonPart, UserClientPartData clientPart) { }

	[CompilerGenerated]
	public UserClientPartData get_ClientPart() { }

	[CompilerGenerated]
	public UserCommonPartData get_CommonPart() { }

}

