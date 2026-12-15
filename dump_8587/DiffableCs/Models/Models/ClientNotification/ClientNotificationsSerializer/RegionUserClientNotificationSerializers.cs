namespace Models.ClientNotification.ClientNotificationsSerializer;

public class RegionUserClientNotificationSerializers : ClientNotificationSerializers
{
	private readonly IClientNotificationSerializer<PartyKicked> _partyKickedSerializer; //Field offset: 0x18
	private readonly IClientNotificationSerializer<PartySettlementLimit> _partySettlementLimitSerializer; //Field offset: 0x20
	private readonly IClientNotificationSerializer<PartyEnterError> _partyEnterErrorSerializer; //Field offset: 0x28
	private readonly IClientNotificationSerializer<FindBattleError> _findBattleErrorSerializer; //Field offset: 0x30
	private readonly IClientNotificationSerializer<FindClanBattleLimit> _findClanBattleLimitSerializer; //Field offset: 0x38
	private readonly IClientNotificationSerializer<JoinSettlementLimit> _joinSettlementLimitSerializer; //Field offset: 0x40
	private readonly IClientNotificationSerializer<ChangePlotAddressFullSettlementError> _changePlotAddressFullSettlementErrorSerializer; //Field offset: 0x48
	private readonly IClientNotificationSerializer<ChangePlotAddressSlotOccupiedError> _changePlotAddressSlotOccupiedErrorSerializer; //Field offset: 0x50
	private readonly IClientNotificationSerializer<PlotAlarm> _plotAlarmSerializer; //Field offset: 0x58
	private readonly IClientNotificationSerializer<JoinSectorCenterLimit> _joinSectorCenterLimitSerializer; //Field offset: 0x60
	private readonly IClientNotificationSerializer<PartySectorCenterLimit> _partySectorCenterLimitSerializer; //Field offset: 0x68
	private readonly IClientNotificationSerializer<AchievementUnlocked> _achievementUnlockedSerializer; //Field offset: 0x70

	public RegionUserClientNotificationSerializers() { }

	public virtual void Encode(IBinaryWriteStream stream, ClientNotification notification) { }

	protected virtual bool TryDecode(IBinaryReadStream stream, IClientNotificationHeader header, out ClientNotification data) { }

}

