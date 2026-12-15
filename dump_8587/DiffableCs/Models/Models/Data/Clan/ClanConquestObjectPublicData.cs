namespace Models.Data.Clan;

public class ClanConquestObjectPublicData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanTag>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanEmblemDescription> <Emblem>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ClanBattleStartOffsetIndex>k__BackingField; //Field offset: 0x38

	public IPrimitiveData<Int32> ClanBattleStartOffsetIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> ClanName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> ClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanEmblemDescription> Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanConquestObjectPublicData(ClanConquestObjectData data) { }

	public ClanConquestObjectPublicData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ClanBattleStartOffsetIndex() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanName() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanEmblemDescription> get_Emblem() { }

}

