namespace Game.Battle.EntityModel.PlotContainer;

public class PlotContainerTargetProvider : TargetProvider
{
	private readonly PlotContainerTargetActions _targetActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly BattleModel _battleModel; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x38
	private readonly BreachEntityModel _breachEntity; //Field offset: 0x40
	private readonly int _modelEntityId; //Field offset: 0x48

	public PlotContainerTargetProvider(PlotContainerModel plotContainerModel, PlotContainerTargetActions targetActions, BattleScreenContent screenContent, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel) { }

	private LocalizedString GetOwnerOrPartyMemberOpenInvalidNotification() { }

	private ITargetAction GetPartyMemberOwnerTargetAction() { }

	private LocalizedString GetPerformInvalidNotification(BattleCharacterModel player) { }

	private LocalizedString GetRepairInvalidNotification() { }

	private ITargetAction GetSelfOwnerTargetAction() { }

	private LocalizedString GetStrangerOpenInvalidNotification() { }

	private ITargetAction GetStrangerTargetAction() { }

	protected virtual ITargetAction GetTargetAction() { }

}

