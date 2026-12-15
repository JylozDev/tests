namespace Game.Global.Party;

public class PartyMemberModel
{
	private readonly PartyMemberData _partyMemberData; //Field offset: 0x10
	public readonly LerpPositionModel PositionModel; //Field offset: 0x18
	public readonly CharacterRotationModel RotationModel; //Field offset: 0x20
	public readonly LerpPositionModel VehiclePositionModel; //Field offset: 0x28
	private IMemberBattleDataModel _characterInfo; //Field offset: 0x30
	private BattlePartyMemberData _battlePartyMemberData; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x40

	public string ClanTag
	{
		 get { } //Length: 79
	}

	public int Index
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsExist
	{
		 get { } //Length: 86
	}

	public bool IsInClanBattle
	{
		 get { } //Length: 165
	}

	public bool IsInRealm
	{
		 get { } //Length: 143
	}

	public bool IsInRobbery
	{
		 get { } //Length: 165
	}

	public bool IsInSettlement
	{
		 get { } //Length: 153
	}

	public bool IsLeader
	{
		 get { } //Length: 79
	}

	public bool IsParticipatingInPartyEnter
	{
		 get { } //Length: 79
	}

	public LocationDescription LocationCity
	{
		 get { } //Length: 79
	}

	public string Nickname
	{
		 get { } //Length: 79
	}

	public SectorDescription PlotSector
	{
		 get { } //Length: 79
	}

	public SettlementDescription PlotSettlement
	{
		 get { } //Length: 79
	}

	public long PublicId
	{
		 get { } //Length: 79
	}

	public PartyReadyCheckStatusDescription ReadyCheckStatusDescription
	{
		 get { } //Length: 79
	}

	public SectorDescription Sector
	{
		 get { } //Length: 79
	}

	public SettlementDescription Settlement
	{
		 get { } //Length: 79
	}

	public PartyMemberModel(int index, PartyMemberData partyMemberData) { }

	public void ClearInfo() { }

	public string get_ClanTag() { }

	[CompilerGenerated]
	public int get_Index() { }

	public bool get_IsExist() { }

	public bool get_IsInClanBattle() { }

	public bool get_IsInRealm() { }

	public bool get_IsInRobbery() { }

	public bool get_IsInSettlement() { }

	public bool get_IsLeader() { }

	public bool get_IsParticipatingInPartyEnter() { }

	public LocationDescription get_LocationCity() { }

	public string get_Nickname() { }

	public SectorDescription get_PlotSector() { }

	public SettlementDescription get_PlotSettlement() { }

	public long get_PublicId() { }

	public PartyReadyCheckStatusDescription get_ReadyCheckStatusDescription() { }

	public SectorDescription get_Sector() { }

	public SettlementDescription get_Settlement() { }

	public bool OwnsSettlement(SectorDescription sector, SettlementDescription settlement) { }

	public void SetCharacterInfo(BattlePartyMemberData battlePartyMemberData) { }

	public void SetPlayerInfo(BattleCharacterModel battleCharacterModel, PlayerBattleModel playerBattleModel) { }

	public void SyncTransformByData() { }

	public void SyncTransformByEntity(Vector3 position, float yaw) { }

	public void SyncVehicleTransformByData(PartyVehicleData partyVehicleData) { }

	public void SyncVehicleTransformByEntity(Vector3 position) { }

	public bool TryGetCharacterInfo(out IMemberBattleDataModel characterInfo) { }

}

