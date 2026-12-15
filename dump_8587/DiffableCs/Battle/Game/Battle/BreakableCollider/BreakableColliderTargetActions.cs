namespace Game.Battle.BreakableCollider;

public class BreakableColliderTargetActions
{
	private readonly int _breakableColliderId; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x38
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x40
	private bool _isAlarmEnabled; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetAction <Break>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly UnavailableTargetAction <BreakUnavailableRole>k__BackingField; //Field offset: 0x58

	public TargetAction Break
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UnavailableTargetAction BreakUnavailableRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableColliderTargetActions(LocationBreakableColliderDescription breakableColliderDescription, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalModel globalModel) { }

	[CompilerGenerated]
	public TargetAction get_Break() { }

	[CompilerGenerated]
	public UnavailableTargetAction get_BreakUnavailableRole() { }

	private void SendBreakInput() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

	private void UnavailableRole() { }

}

