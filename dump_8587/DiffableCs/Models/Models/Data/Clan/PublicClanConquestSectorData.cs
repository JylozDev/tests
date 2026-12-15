namespace Models.Data.Clan;

public class PublicClanConquestSectorData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanTag>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanName>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanEmblemDescription> <Emblem>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ClanBattleStartOffsetIndex>k__BackingField; //Field offset: 0x40

	public IPrimitiveData<Int32> ClanBattleStartOffsetIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> ClanId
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

	public PublicClanConquestSectorData() { }

	public PublicClanConquestSectorData(ClanConquestSectorData data) { }

	private PublicClanConquestSectorData(IPrimitiveData<String> clanId, IPrimitiveData<String> clanTag, IPrimitiveData<String> clanName, IPrimitiveData<ClanEmblemDescription> emblem, IPrimitiveData<Int32> clanBattleStartOffsetIndex) { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ClanBattleStartOffsetIndex() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanId() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanName() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanEmblemDescription> get_Emblem() { }

}

