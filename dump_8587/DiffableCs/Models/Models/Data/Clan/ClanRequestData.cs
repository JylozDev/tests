namespace Models.Data.Clan;

public class ClanRequestData : OptionCompositeData<RoomDataOption>
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PublicId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ExpirationTs>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Int64> ExpirationTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanRequestData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ExpirationTs() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Name() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PublicId() { }

}

