namespace Game.Battle.Entities.Building;

public class CumulativeChargerTargetActions
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private readonly int _entityId; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <BeginCharging>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ITargetAction <ChargeUnavailableRole>k__BackingField; //Field offset: 0x50

	public TargetAction BeginCharging
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITargetAction ChargeUnavailableRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CumulativeChargerTargetActions(CumulativeChargerViewDescriptions viewDescriptions, UnavailableTargetActionsKeys unavailableKeys, PersonalNotificationModel personalNotificationModel, BattleModel battleModel, LocationCumulativeChargerDescription locationDescription, GlobalUISoundModel uiSoundModel, BattleScreenContent content) { }

	private void ChargeUnavailable() { }

	private void Charging() { }

	[CompilerGenerated]
	public TargetAction get_BeginCharging() { }

	[CompilerGenerated]
	public ITargetAction get_ChargeUnavailableRole() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

