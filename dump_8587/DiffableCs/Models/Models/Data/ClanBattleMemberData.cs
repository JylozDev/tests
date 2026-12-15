namespace Models.Data;

public class ClanBattleMemberData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanBattleLeftReason> <LeftReason>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanRankDescription> <Rank>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<BattleCharacterSlotDescription> <BattleCharacterSlot>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Nickname>k__BackingField; //Field offset: 0x38

	public IPrimitiveData<BattleCharacterSlotDescription> BattleCharacterSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanBattleLeftReason> LeftReason
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Nickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<ClanRankDescription> Rank
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleMemberData() { }

	[CompilerGenerated]
	public IPrimitiveData<BattleCharacterSlotDescription> get_BattleCharacterSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanBattleLeftReason> get_LeftReason() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Nickname() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanRankDescription> get_Rank() { }

}

