namespace Models.Data.Chat;

public class PrivateChatUserData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <Ts>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Name>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<String> Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> Ts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PrivateChatUserData() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Name() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_Ts() { }

}

