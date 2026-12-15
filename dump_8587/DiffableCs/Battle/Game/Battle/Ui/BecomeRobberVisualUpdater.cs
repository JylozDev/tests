namespace Game.Battle.Ui;

internal class BecomeRobberVisualUpdater : IUpdater
{
	private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x10
	private readonly InputHoldModel _becomeRobberInputModel; //Field offset: 0x18
	private readonly BecomeRobberPanelView _view; //Field offset: 0x20
	private readonly PartyModel _partyModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotification; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableTargetActionsKeys; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48

	public BecomeRobberVisualUpdater(BattleModel battleModel, BecomeRobberPanelView view, PartyModel partyModel, PersonalNotificationModel personalNotification, UnavailableTargetActionsKeys unavailableTargetActionsKeys) { }

	public override void Update() { }

}

