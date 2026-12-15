namespace Models.Data;

public class BattleCharacterSlotData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PublicId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanTag>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <EOSProductUserId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasChatAccess>k__BackingField; //Field offset: 0x40

	public IPrimitiveData<String> ClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> EOSProductUserId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> HasChatAccess
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterSlotData() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_EntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_EOSProductUserId() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasChatAccess() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PublicId() { }

}

