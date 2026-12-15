namespace Game.Battle.EntityModel.PointOfInterest;

public class PointOfInterestTargetProvider : TargetActionsProvider
{
	private readonly PointOfInterestTargetActions _actions; //Field offset: 0x20
	private readonly PointOfInterestModel _model; //Field offset: 0x28
	private readonly BattleModel _battleModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40

	public PointOfInterestTargetProvider(PointOfInterestTargetActions actions, PointOfInterestModel model, BattleModel battleModel, UnavailableTargetActionsKeys unavailableKeys, INow now) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

	private bool TryGetRoleInvalidNotification(PlayerRoleDescription role, out LocalizedString notification, out LocalizedString description) { }

}

