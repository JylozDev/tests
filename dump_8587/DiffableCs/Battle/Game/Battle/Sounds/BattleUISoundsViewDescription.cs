namespace Game.Battle.Sounds;

public class BattleUISoundsViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenLootDialog>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenVanDialog>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenLaptopDialog>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenEmotionDialog>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Header("Инвентарь")]
	[SerializeField]
	private Event <OpenInventory>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Event <CloseInventory>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Event <ChargeCumulativeItem>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Event <FullChargedCumulativeItem>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[Header("PopUpPresentation")]
	[SerializeField]
	private Event <OpenPresentationDialog>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Event <DropItem>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Event <UnsetItem>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Event <ChangeDirtyMoney>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[Header("Нотификации")]
	[SerializeField]
	private Event <MainMenuTransition>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private Event <ReceiveDefaultItem>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Event <ReceiveKeyItem>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private Event <LoseItem>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Event <CriminalNeutralizeReward>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private Event <CriminalArrestReward>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private Event <CriminalLeaveLocation>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private Event <CriminalArrested>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private Event <CriminalEliminated>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Event <UnlockingBankSafeDefault>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private Event <UnlockingBankSafeForRobber>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private Event <UnlockingBankSafeForCop>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private Event <UnlockBankSafeDefault>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private Event <UnlockBankSafeForRobber>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private Event <UnlockBankSafeForCop>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private Event <GrandHeist>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[Header("Карта")]
	[SerializeField]
	private Event <OpenMap>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private Event <CloseMap>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private Event <ShowBuildingInfo>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private Event <MapTabOpen>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private Event <MapTabClose>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private Event <UIMapClick>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private Event <MapMovePlot>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private Event <PutMapMarker>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[SerializeField]
	private Event <DeleteMapMarker>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[Header("Эвенты")]
	[SerializeField]
	private Event <EventNew>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	[SerializeField]
	private Event <EventCompleted>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	[Header("Сигнализация")]
	[SerializeField]
	private RTPC <AlarmCountdownTime>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[SerializeField]
	private Event <AlarmTimerStart>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[SerializeField]
	private Event <AlarmTimerTick>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[SerializeField]
	private Event <AlarmTimerAbortion>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[SerializeField]
	private Event <AlarmTimerEnd>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenClanBattle>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	[SerializeField]
	private Event <CloseClanBattle>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[SerializeField]
	private Event <ClanBattleStart>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	[SerializeField]
	private Event <ClanBattleWin>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	[SerializeField]
	private Event <ClanBattleLoose>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	[SerializeField]
	private RTPC <ClanBattleStartCooldownTime>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	[SerializeField]
	private Event <UnloadWeapon>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	[SerializeField]
	private Event <DealCargoExchanger>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	[SerializeField]
	private Event <SearchHideObjectSuccess>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	[SerializeField]
	private Event <CollectionGetRewardEvent>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	[SerializeField]
	private Event <AuthorityLevelUpEvent>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	[SerializeField]
	private Event <BarterDeal>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	[SerializeField]
	private Event <CopEquipChanged>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	[SerializeField]
	private Event <UnlockVendorTree>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	[Header("Снятие наличных")]
	[SerializeField]
	private Event <CashWithdrawalAtmOpen>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	[SerializeField]
	private Event <CashWithdrawalNpcOpen>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	[Header("Рулетка")]
	[SerializeField]
	private Event <RouletteApplyBet>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	[SerializeField]
	private Event <RouletteRevokeBet>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	[SerializeField]
	private Event <RouletteRollPhase>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	[SerializeField]
	private Event <RouletteWinnerNumber>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	[SerializeField]
	private Event <RouletteNoReward>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	[SerializeField]
	private Event <RouletteWin>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	[SerializeField]
	private Event <RouletteBigWin>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	[Header("Обмен валют")]
	[SerializeField]
	private Event <CurrencyExchange>k__BackingField; //Field offset: 0x230

	public private RTPC AlarmCountdownTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event AlarmTimerAbortion
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event AlarmTimerEnd
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event AlarmTimerStart
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event AlarmTimerTick
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event AuthorityLevelUpEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event BarterDeal
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CashWithdrawalAtmOpen
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CashWithdrawalNpcOpen
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ChangeDirtyMoney
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event ChargeCumulativeItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event ClanBattleLoose
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ClanBattleStart
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RTPC ClanBattleStartCooldownTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ClanBattleWin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CloseClanBattle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CloseInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event CloseMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CollectionGetRewardEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CopEquipChanged
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CriminalArrested
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CriminalArrestReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CriminalEliminated
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CriminalLeaveLocation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CriminalNeutralizeReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event CurrencyExchange
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event DealCargoExchanger
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event DeleteMapMarker
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event DropItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event EventCompleted
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event EventNew
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event FullChargedCumulativeItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event GrandHeist
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event LoseItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event MainMenuTransition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event MapMovePlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event MapTabClose
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event MapTabOpen
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event OpenClanBattle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event OpenEmotionDialog
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenLaptopDialog
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenLootDialog
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event OpenPresentationDialog
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenVanDialog
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event PutMapMarker
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ReceiveDefaultItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Event ReceiveKeyItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event RouletteApplyBet
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event RouletteBigWin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event RouletteNoReward
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event RouletteRevokeBet
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event RouletteRollPhase
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event RouletteWin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event RouletteWinnerNumber
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event SearchHideObjectSuccess
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event ShowBuildingInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UIMapClick
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UnloadWeapon
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UnlockBankSafeDefault
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UnlockBankSafeForCop
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UnlockBankSafeForRobber
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UnlockingBankSafeDefault
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UnlockingBankSafeForCop
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UnlockingBankSafeForRobber
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UnlockVendorTree
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Event UnsetItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BattleUISoundsViewDescription() { }

	[CompilerGenerated]
	public RTPC get_AlarmCountdownTime() { }

	[CompilerGenerated]
	public Event get_AlarmTimerAbortion() { }

	[CompilerGenerated]
	public Event get_AlarmTimerEnd() { }

	[CompilerGenerated]
	public Event get_AlarmTimerStart() { }

	[CompilerGenerated]
	public Event get_AlarmTimerTick() { }

	[CompilerGenerated]
	public Event get_AuthorityLevelUpEvent() { }

	[CompilerGenerated]
	public Event get_BarterDeal() { }

	[CompilerGenerated]
	public Event get_CashWithdrawalAtmOpen() { }

	[CompilerGenerated]
	public Event get_CashWithdrawalNpcOpen() { }

	[CompilerGenerated]
	public Event get_ChangeDirtyMoney() { }

	[CompilerGenerated]
	public Event get_ChargeCumulativeItem() { }

	[CompilerGenerated]
	public Event get_ClanBattleLoose() { }

	[CompilerGenerated]
	public Event get_ClanBattleStart() { }

	[CompilerGenerated]
	public RTPC get_ClanBattleStartCooldownTime() { }

	[CompilerGenerated]
	public Event get_ClanBattleWin() { }

	[CompilerGenerated]
	public Event get_CloseClanBattle() { }

	[CompilerGenerated]
	public Event get_CloseInventory() { }

	[CompilerGenerated]
	public Event get_CloseMap() { }

	[CompilerGenerated]
	public Event get_CollectionGetRewardEvent() { }

	[CompilerGenerated]
	public Event get_CopEquipChanged() { }

	[CompilerGenerated]
	public Event get_CriminalArrested() { }

	[CompilerGenerated]
	public Event get_CriminalArrestReward() { }

	[CompilerGenerated]
	public Event get_CriminalEliminated() { }

	[CompilerGenerated]
	public Event get_CriminalLeaveLocation() { }

	[CompilerGenerated]
	public Event get_CriminalNeutralizeReward() { }

	[CompilerGenerated]
	public Event get_CurrencyExchange() { }

	[CompilerGenerated]
	public Event get_DealCargoExchanger() { }

	[CompilerGenerated]
	public Event get_DeleteMapMarker() { }

	[CompilerGenerated]
	public Event get_DropItem() { }

	[CompilerGenerated]
	public Event get_EventCompleted() { }

	[CompilerGenerated]
	public Event get_EventNew() { }

	[CompilerGenerated]
	public Event get_FullChargedCumulativeItem() { }

	[CompilerGenerated]
	public Event get_GrandHeist() { }

	[CompilerGenerated]
	public Event get_LoseItem() { }

	[CompilerGenerated]
	public Event get_MainMenuTransition() { }

	[CompilerGenerated]
	public Event get_MapMovePlot() { }

	[CompilerGenerated]
	public Event get_MapTabClose() { }

	[CompilerGenerated]
	public Event get_MapTabOpen() { }

	[CompilerGenerated]
	public Event get_OpenClanBattle() { }

	[CompilerGenerated]
	public Event get_OpenEmotionDialog() { }

	[CompilerGenerated]
	public Event get_OpenInventory() { }

	[CompilerGenerated]
	public Event get_OpenLaptopDialog() { }

	[CompilerGenerated]
	public Event get_OpenLootDialog() { }

	[CompilerGenerated]
	public Event get_OpenMap() { }

	[CompilerGenerated]
	public Event get_OpenPresentationDialog() { }

	[CompilerGenerated]
	public Event get_OpenVanDialog() { }

	[CompilerGenerated]
	public Event get_PutMapMarker() { }

	[CompilerGenerated]
	public Event get_ReceiveDefaultItem() { }

	[CompilerGenerated]
	public Event get_ReceiveKeyItem() { }

	[CompilerGenerated]
	public Event get_RouletteApplyBet() { }

	[CompilerGenerated]
	public Event get_RouletteBigWin() { }

	[CompilerGenerated]
	public Event get_RouletteNoReward() { }

	[CompilerGenerated]
	public Event get_RouletteRevokeBet() { }

	[CompilerGenerated]
	public Event get_RouletteRollPhase() { }

	[CompilerGenerated]
	public Event get_RouletteWin() { }

	[CompilerGenerated]
	public Event get_RouletteWinnerNumber() { }

	[CompilerGenerated]
	public Event get_SearchHideObjectSuccess() { }

	[CompilerGenerated]
	public Event get_ShowBuildingInfo() { }

	[CompilerGenerated]
	public Event get_UIMapClick() { }

	[CompilerGenerated]
	public Event get_UnloadWeapon() { }

	[CompilerGenerated]
	public Event get_UnlockBankSafeDefault() { }

	[CompilerGenerated]
	public Event get_UnlockBankSafeForCop() { }

	[CompilerGenerated]
	public Event get_UnlockBankSafeForRobber() { }

	[CompilerGenerated]
	public Event get_UnlockingBankSafeDefault() { }

	[CompilerGenerated]
	public Event get_UnlockingBankSafeForCop() { }

	[CompilerGenerated]
	public Event get_UnlockingBankSafeForRobber() { }

	[CompilerGenerated]
	public Event get_UnlockVendorTree() { }

	[CompilerGenerated]
	public Event get_UnsetItem() { }

	[CompilerGenerated]
	private void set_AlarmCountdownTime(RTPC value) { }

	[CompilerGenerated]
	private void set_AlarmTimerAbortion(Event value) { }

	[CompilerGenerated]
	private void set_AlarmTimerEnd(Event value) { }

	[CompilerGenerated]
	private void set_AlarmTimerStart(Event value) { }

	[CompilerGenerated]
	private void set_AlarmTimerTick(Event value) { }

	[CompilerGenerated]
	private void set_AuthorityLevelUpEvent(Event value) { }

	[CompilerGenerated]
	private void set_BarterDeal(Event value) { }

	[CompilerGenerated]
	private void set_CashWithdrawalAtmOpen(Event value) { }

	[CompilerGenerated]
	private void set_CashWithdrawalNpcOpen(Event value) { }

	[CompilerGenerated]
	private void set_ChangeDirtyMoney(Event value) { }

	[CompilerGenerated]
	private void set_ChargeCumulativeItem(Event value) { }

	[CompilerGenerated]
	private void set_ClanBattleLoose(Event value) { }

	[CompilerGenerated]
	private void set_ClanBattleStart(Event value) { }

	[CompilerGenerated]
	private void set_ClanBattleStartCooldownTime(RTPC value) { }

	[CompilerGenerated]
	private void set_ClanBattleWin(Event value) { }

	[CompilerGenerated]
	private void set_CloseClanBattle(Event value) { }

	[CompilerGenerated]
	private void set_CloseInventory(Event value) { }

	[CompilerGenerated]
	private void set_CloseMap(Event value) { }

	[CompilerGenerated]
	private void set_CollectionGetRewardEvent(Event value) { }

	[CompilerGenerated]
	private void set_CopEquipChanged(Event value) { }

	[CompilerGenerated]
	private void set_CriminalArrested(Event value) { }

	[CompilerGenerated]
	private void set_CriminalArrestReward(Event value) { }

	[CompilerGenerated]
	private void set_CriminalEliminated(Event value) { }

	[CompilerGenerated]
	private void set_CriminalLeaveLocation(Event value) { }

	[CompilerGenerated]
	private void set_CriminalNeutralizeReward(Event value) { }

	[CompilerGenerated]
	private void set_CurrencyExchange(Event value) { }

	[CompilerGenerated]
	private void set_DealCargoExchanger(Event value) { }

	[CompilerGenerated]
	private void set_DeleteMapMarker(Event value) { }

	[CompilerGenerated]
	private void set_DropItem(Event value) { }

	[CompilerGenerated]
	private void set_EventCompleted(Event value) { }

	[CompilerGenerated]
	private void set_EventNew(Event value) { }

	[CompilerGenerated]
	private void set_FullChargedCumulativeItem(Event value) { }

	[CompilerGenerated]
	private void set_GrandHeist(Event value) { }

	[CompilerGenerated]
	private void set_LoseItem(Event value) { }

	[CompilerGenerated]
	private void set_MainMenuTransition(Event value) { }

	[CompilerGenerated]
	private void set_MapMovePlot(Event value) { }

	[CompilerGenerated]
	private void set_MapTabClose(Event value) { }

	[CompilerGenerated]
	private void set_MapTabOpen(Event value) { }

	[CompilerGenerated]
	private void set_OpenClanBattle(Event value) { }

	[CompilerGenerated]
	private void set_OpenEmotionDialog(Event value) { }

	[CompilerGenerated]
	private void set_OpenInventory(Event value) { }

	[CompilerGenerated]
	private void set_OpenLaptopDialog(Event value) { }

	[CompilerGenerated]
	private void set_OpenLootDialog(Event value) { }

	[CompilerGenerated]
	private void set_OpenMap(Event value) { }

	[CompilerGenerated]
	private void set_OpenPresentationDialog(Event value) { }

	[CompilerGenerated]
	private void set_OpenVanDialog(Event value) { }

	[CompilerGenerated]
	private void set_PutMapMarker(Event value) { }

	[CompilerGenerated]
	private void set_ReceiveDefaultItem(Event value) { }

	[CompilerGenerated]
	private void set_ReceiveKeyItem(Event value) { }

	[CompilerGenerated]
	private void set_RouletteApplyBet(Event value) { }

	[CompilerGenerated]
	private void set_RouletteBigWin(Event value) { }

	[CompilerGenerated]
	private void set_RouletteNoReward(Event value) { }

	[CompilerGenerated]
	private void set_RouletteRevokeBet(Event value) { }

	[CompilerGenerated]
	private void set_RouletteRollPhase(Event value) { }

	[CompilerGenerated]
	private void set_RouletteWin(Event value) { }

	[CompilerGenerated]
	private void set_RouletteWinnerNumber(Event value) { }

	[CompilerGenerated]
	private void set_SearchHideObjectSuccess(Event value) { }

	[CompilerGenerated]
	private void set_ShowBuildingInfo(Event value) { }

	[CompilerGenerated]
	private void set_UIMapClick(Event value) { }

	[CompilerGenerated]
	private void set_UnloadWeapon(Event value) { }

	[CompilerGenerated]
	private void set_UnlockBankSafeDefault(Event value) { }

	[CompilerGenerated]
	private void set_UnlockBankSafeForCop(Event value) { }

	[CompilerGenerated]
	private void set_UnlockBankSafeForRobber(Event value) { }

	[CompilerGenerated]
	private void set_UnlockingBankSafeDefault(Event value) { }

	[CompilerGenerated]
	private void set_UnlockingBankSafeForCop(Event value) { }

	[CompilerGenerated]
	private void set_UnlockingBankSafeForRobber(Event value) { }

	[CompilerGenerated]
	private void set_UnlockVendorTree(Event value) { }

	[CompilerGenerated]
	private void set_UnsetItem(Event value) { }

}

