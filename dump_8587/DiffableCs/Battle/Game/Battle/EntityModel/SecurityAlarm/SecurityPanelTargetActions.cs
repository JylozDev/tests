namespace Game.Battle.EntityModel.SecurityAlarm;

public class SecurityPanelTargetActions
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly SecurityPanelModel _serverModel; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <Hack>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetAction <Repair>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ITargetAction <HackUnavailableRole>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ITargetAction <RepairUnavailableRole>k__BackingField; //Field offset: 0x60

	public TargetAction Hack
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITargetAction HackUnavailableRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction Repair
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITargetAction RepairUnavailableRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SecurityPanelTargetActions(BattleModel battleModel, SecurityPanelModel serverModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent screenContent) { }

	[CompilerGenerated]
	public TargetAction get_Hack() { }

	[CompilerGenerated]
	public ITargetAction get_HackUnavailableRole() { }

	[CompilerGenerated]
	public TargetAction get_Repair() { }

	[CompilerGenerated]
	public ITargetAction get_RepairUnavailableRole() { }

	private void HackSecurityPanel() { }

	private void RepairSecurityPanel() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableHack() { }

	private void UnavailableRepair() { }

}

