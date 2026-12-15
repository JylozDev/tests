namespace Models.Models.RegionUserBattleRoom;

public class RegionUserBattleRoomModel
{
	private readonly IPrimitiveData<UserBattleStateDescription> _battleState; //Field offset: 0x10
	private readonly IPrimitiveData<String> _room; //Field offset: 0x18
	private readonly IPrimitiveData<BattleModeDescription> _battleMode; //Field offset: 0x20
	private readonly IPrimitiveData<BattlePartyModeDescription> _battlePartyMode; //Field offset: 0x28
	private readonly IPrimitiveData<LocationDescription> _location; //Field offset: 0x30
	private readonly IPrimitiveData<SectorDescription> _sector; //Field offset: 0x38
	private readonly IPrimitiveData<SettlementDescription> _settlement; //Field offset: 0x40
	private readonly IPrimitiveData<BattleUserTypeDescription> _battleUserType; //Field offset: 0x48
	private readonly IPrimitiveData<Boolean> _isSearchingRobbery; //Field offset: 0x50
	private readonly IPrimitiveData<Boolean> _isSearchingClanBattle; //Field offset: 0x58
	private readonly IPrimitiveData<Boolean> _isSearchingBattleRoomForObserver; //Field offset: 0x60
	private readonly IPrimitiveData<Boolean> _isSearchingPrison; //Field offset: 0x68
	private readonly IPrimitiveData<Boolean> _isSearchingHub; //Field offset: 0x70
	private readonly IPrimitiveData<Boolean> _isSearchingSectorCenter; //Field offset: 0x78
	[CompilerGenerated]
	private readonly BattleConnectionModel <BattleConnectionModel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IBattleModeRoomState <SettlementRoomState>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IBattleModeRoomState <ShooterRoomState>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IBattleModeRoomState <ClanBattleRoomState>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IBattleModeRoomState <PrisonRoomState>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IBattleModeRoomState <HubRoomState>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IBattleModeRoomState <SectorCenterRoomState>k__BackingField; //Field offset: 0xB0

	public BattleConnectionModel BattleConnectionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleModeDescription BattleMode
	{
		 get { } //Length: 181
	}

	public BattlePartyModeDescription BattlePartyMode
	{
		 get { } //Length: 181
	}

	public UserBattleStateDescription BattleState
	{
		 get { } //Length: 181
		 set { } //Length: 194
	}

	public BattleUserTypeDescription BattleUserType
	{
		 get { } //Length: 181
	}

	public IBattleModeRoomState ClanBattleRoomState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IBattleModeRoomState HubRoomState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsSearchingBattle
	{
		 get { } //Length: 376
	}

	public bool IsSearchingBattleRoomForObserver
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public bool IsSearchingClanBattle
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public bool IsSearchingHub
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public bool IsSearchingPrison
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public bool IsSearchingRobbery
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public bool IsSearchingSectorCenter
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public LocationDescription Location
	{
		 get { } //Length: 181
	}

	public IBattleModeRoomState PrisonRoomState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Room
	{
		 get { } //Length: 70
	}

	public SectorDescription Sector
	{
		 get { } //Length: 70
	}

	public IBattleModeRoomState SectorCenterRoomState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SettlementDescription Settlement
	{
		 get { } //Length: 70
	}

	public IBattleModeRoomState SettlementRoomState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IBattleModeRoomState ShooterRoomState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RegionUserBattleRoomModel(RegionUserClientPartData clientPart) { }

	[CompilerGenerated]
	public BattleConnectionModel get_BattleConnectionModel() { }

	public BattleModeDescription get_BattleMode() { }

	public BattlePartyModeDescription get_BattlePartyMode() { }

	public UserBattleStateDescription get_BattleState() { }

	public BattleUserTypeDescription get_BattleUserType() { }

	[CompilerGenerated]
	public IBattleModeRoomState get_ClanBattleRoomState() { }

	[CompilerGenerated]
	public IBattleModeRoomState get_HubRoomState() { }

	public bool get_IsSearchingBattle() { }

	public bool get_IsSearchingBattleRoomForObserver() { }

	public bool get_IsSearchingClanBattle() { }

	public bool get_IsSearchingHub() { }

	public bool get_IsSearchingPrison() { }

	public bool get_IsSearchingRobbery() { }

	public bool get_IsSearchingSectorCenter() { }

	public LocationDescription get_Location() { }

	[CompilerGenerated]
	public IBattleModeRoomState get_PrisonRoomState() { }

	public string get_Room() { }

	public SectorDescription get_Sector() { }

	[CompilerGenerated]
	public IBattleModeRoomState get_SectorCenterRoomState() { }

	public SettlementDescription get_Settlement() { }

	[CompilerGenerated]
	public IBattleModeRoomState get_SettlementRoomState() { }

	[CompilerGenerated]
	public IBattleModeRoomState get_ShooterRoomState() { }

	public void set_BattleState(UserBattleStateDescription value) { }

	public void set_IsSearchingBattleRoomForObserver(bool value) { }

	public void set_IsSearchingClanBattle(bool value) { }

	public void set_IsSearchingHub(bool value) { }

	public void set_IsSearchingPrison(bool value) { }

	public void set_IsSearchingRobbery(bool value) { }

	public void set_IsSearchingSectorCenter(bool value) { }

	public void SetRoom(string room, BattleModeDescription battleMode, BattlePartyModeDescription battlePartyMode, LocationDescription location, SectorDescription sector, SettlementDescription settlement, BattleUserTypeDescription battleUserType) { }

	public void UnsetRoom() { }

}

