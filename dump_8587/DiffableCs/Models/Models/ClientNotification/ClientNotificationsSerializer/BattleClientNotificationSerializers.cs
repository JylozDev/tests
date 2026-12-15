namespace Models.ClientNotification.ClientNotificationsSerializer;

public class BattleClientNotificationSerializers : ClientNotificationSerializers
{
	private readonly IClientNotificationSerializer<CriminalFled> _criminalFledClientNotificationSerializer; //Field offset: 0x18
	private readonly IClientNotificationSerializer<CriminalNeutralized> _criminalNeutralizedClientNotificationSerializer; //Field offset: 0x20
	private readonly IClientNotificationSerializer<CriminalNeutralizeReward> _criminalNeutralizeRewardClientNotificationSerializer; //Field offset: 0x28
	private readonly IClientNotificationSerializer<StartHiding> _startHideObjectNotificationSerializer; //Field offset: 0x30
	private readonly IClientNotificationSerializer<StopHiding> _stopHideObjectNotificationSerializer; //Field offset: 0x38
	private readonly IClientNotificationSerializer<LootInfo> _lootInfoClientNotificationSerializer; //Field offset: 0x40
	private readonly IClientNotificationSerializer<HideObjectChecked> _hideObjectCheckedClientNotificationSerializer; //Field offset: 0x48
	private readonly IClientNotificationSerializer<InventoryItemUsed> _inventoryItemUsedClientNotificationSerializer; //Field offset: 0x50
	private readonly IClientNotificationSerializer<NotEmptyHideObjectUsed> _notEmptyHideObjectUsedClientNotificationSerializer; //Field offset: 0x58
	private readonly IClientNotificationSerializer<RobberArrested> _robberArrestedClientNotificationSerializer; //Field offset: 0x60
	private readonly IClientNotificationSerializer<VigilantNpcCall> _vigilantNpcCallClientNotificationSerializer; //Field offset: 0x68
	private readonly IClientNotificationSerializer<TakeSettlementTax> _takeSettlementTaxClientNotificationSerializer; //Field offset: 0x70
	private readonly IClientNotificationSerializer<TakeConquestItemsCashReward> _takeConquestItemsCashRewardClientNotificationSerializer; //Field offset: 0x78
	private readonly IClientNotificationSerializer<ChargeCumulativeItems> _chargeCumulativeItemsClientNotificationSerializer; //Field offset: 0x80
	private readonly IClientNotificationSerializer<KillLog> _killLogClientNotificationSerializer; //Field offset: 0x88
	private readonly IClientNotificationSerializer<LocationPlotAlarm> _locationPlotAlarmClientNotificationSerializer; //Field offset: 0x90
	private readonly IClientNotificationSerializer<CopSalaryLimitReached> _copSalaryLimitReachedClientNotificationSerializer; //Field offset: 0x98
	private readonly IClientNotificationSerializer<GrandHeist> _grandHeistClientNotificationSerializer; //Field offset: 0xA0
	private readonly IClientNotificationSerializer<InventorySpaceIsOver> _inventorySpaceIsOverClientNotificationSerializer; //Field offset: 0xA8
	private readonly IClientNotificationSerializer<EvictionFailed> _evictionFailedClientNotificationSerializer; //Field offset: 0xB0
	private readonly IClientNotificationSerializer<RouletteBigWin> _rouletteBigWinClientNotificationSerializer; //Field offset: 0xB8
	private readonly IClientNotificationSerializer<ConsumableItemEmptyResult> _consumableItemResultClientNotificationSerializer; //Field offset: 0xC0
	private readonly IClientNotificationSerializer<PointOfInterestEmpty> _pointOfInterestEmptyClientNotificationSerializer; //Field offset: 0xC8
	private readonly IClientNotificationSerializer<DetentionPointsIncreased> _detentionPointsIncreasedClientNotificationSerializer; //Field offset: 0xD0
	private readonly IClientNotificationSerializer<RouletteRoundResult> _rouletteRoundResultClientNotificationSerializer; //Field offset: 0xD8
	private readonly IClientNotificationSerializer<RouletteWinningNumber> _rouletteWinningNumberClientNotificationSerializer; //Field offset: 0xE0
	private readonly IClientNotificationSerializer<AchievementUnlocked> _achievementUnlockedClientNotificationSerializer; //Field offset: 0xE8
	private readonly IClientNotificationSerializer<NewRealmCreated> _newRealmCreatedClientNotificationSerializer; //Field offset: 0xF0

	public BattleClientNotificationSerializers(LocationDescription locationDescription) { }

	public virtual void Encode(IBinaryWriteStream stream, ClientNotification notification) { }

	protected virtual bool TryDecode(IBinaryReadStream stream, IClientNotificationHeader header, out ClientNotification data) { }

}

