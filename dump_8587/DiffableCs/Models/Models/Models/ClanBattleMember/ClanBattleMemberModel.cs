namespace Models.Models.ClanBattleMember;

public class ClanBattleMemberModel
{
	private readonly ClanBattleMemberData _data; //Field offset: 0x10
	private readonly ClanBattleCharacterPositionData _positionData; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ClanBattleMemberSlotDescription <ClanBattleMemberSlotDescription>k__BackingField; //Field offset: 0x20

	public BattleCharacterSlotDescription BattleCharacterSlotDescription
	{
		 get { } //Length: 195
	}

	public ClanBattleMemberSlotDescription ClanBattleMemberSlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsAlive
	{
		 get { } //Length: 186
	}

	public bool IsEmpty
	{
		 get { } //Length: 92
	}

	public ClanBattleLeftReason LeftReason
	{
		 get { } //Length: 195
	}

	public string Nickname
	{
		 get { } //Length: 79
	}

	public ClanRankDescription Rank
	{
		 get { } //Length: 79
	}

	public int X
	{
		 get { } //Length: 79
	}

	public int Z
	{
		 get { } //Length: 79
	}

	public ClanBattleMemberModel(ClanBattleMemberData data, ClanBattleMemberSlotDescription clanBattleMemberSlotDescription, ClanBattleCharacterPositionData positionData) { }

	public BattleCharacterSlotDescription get_BattleCharacterSlotDescription() { }

	[CompilerGenerated]
	public ClanBattleMemberSlotDescription get_ClanBattleMemberSlotDescription() { }

	public bool get_IsAlive() { }

	public bool get_IsEmpty() { }

	public ClanBattleLeftReason get_LeftReason() { }

	public string get_Nickname() { }

	public ClanRankDescription get_Rank() { }

	public int get_X() { }

	public int get_Z() { }

	public void Set(BattleCharacterSlotDescription slotDescription, ClanRankDescription rank, string nickname) { }

	public void SetLeft(ClanBattleLeftReason leftReason) { }

	public void SetPosition(int x, int z) { }

	public void Unset() { }

	public void UpdateClanRank(ClanRankDescription clanRank) { }

}

