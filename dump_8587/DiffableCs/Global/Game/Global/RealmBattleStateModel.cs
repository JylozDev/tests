namespace Game.Global;

public class RealmBattleStateModel
{
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x10
	private readonly RegionUserClientData _regionUserData; //Field offset: 0x18
	private SettlementDescription _lastSettlement; //Field offset: 0x20
	private SectorDescription _lastSector; //Field offset: 0x28

	public UserBattleStateDescription BattleState
	{
		 get { } //Length: 29
	}

	public IBattleModeRoomState ClanBattleRoomState
	{
		 get { } //Length: 30
	}

	public IBattleModeRoomState HubRoomState
	{
		 get { } //Length: 30
	}

	public bool IsInClanBattle
	{
		 get { } //Length: 49
	}

	public bool IsInRealm
	{
		 get { } //Length: 127
	}

	public bool IsInSectorCenter
	{
		 get { } //Length: 196
	}

	public bool IsInSettlement
	{
		 get { } //Length: 196
	}

	public bool IsSearchingClanBattle
	{
		 get { } //Length: 29
	}

	public bool IsSearchingHub
	{
		 get { } //Length: 29
	}

	public bool IsSearchingRobbery
	{
		 get { } //Length: 29
	}

	public bool IsSearchingSectorCenter
	{
		 get { } //Length: 29
	}

	public PlotSlotDescription PlotSlotDescription
	{
		 get { } //Length: 211
	}

	public SectorDescription Sector
	{
		 get { } //Length: 248
	}

	public IBattleModeRoomState SectorCenterRoomState
	{
		 get { } //Length: 30
	}

	public SettlementDescription Settlement
	{
		 get { } //Length: 56
	}

	public IBattleModeRoomState SettlementRoomState
	{
		 get { } //Length: 30
	}

	public IBattleModeRoomState ShooterRoomState
	{
		 get { } //Length: 30
	}

	public UserTargetBattleDescription TargetBattle
	{
		 get { } //Length: 211
	}

	public RealmBattleStateModel(RegionUserBattleRoomModel battleRoomModel, RegionUserClientData regionUserData) { }

	public UserBattleStateDescription get_BattleState() { }

	public IBattleModeRoomState get_ClanBattleRoomState() { }

	public IBattleModeRoomState get_HubRoomState() { }

	public bool get_IsInClanBattle() { }

	public bool get_IsInRealm() { }

	public bool get_IsInSectorCenter() { }

	public bool get_IsInSettlement() { }

	public bool get_IsSearchingClanBattle() { }

	public bool get_IsSearchingHub() { }

	public bool get_IsSearchingRobbery() { }

	public bool get_IsSearchingSectorCenter() { }

	public PlotSlotDescription get_PlotSlotDescription() { }

	public SectorDescription get_Sector() { }

	public IBattleModeRoomState get_SectorCenterRoomState() { }

	public SettlementDescription get_Settlement() { }

	public IBattleModeRoomState get_SettlementRoomState() { }

	public IBattleModeRoomState get_ShooterRoomState() { }

	public UserTargetBattleDescription get_TargetBattle() { }

	public void KeepSettlementRoom() { }

}

