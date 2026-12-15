namespace Game.Battle.EntityModel.Door;

public class BuilderDoorTargetProvider : TargetProvider
{
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly BuilderDoorEntityModel _entityModel; //Field offset: 0x28
	private readonly BuilderDoorTargetActions _actions; //Field offset: 0x30
	private readonly UnityRaycastTargetOptions _raycastTargetOptions; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x48
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x50
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x58

	public BuilderDoorTargetProvider(BattleModel battleModel, BattleScreenContent screenContent, BuilderDoorEntityModel entityModel, BuilderDoorTargetActions actions, PlotSlotModel plotSlotModel) { }

	private LocalizedString GetDoorActionNotification(bool hasAccess) { }

	private ITargetAction GetOpenCloseTargetAction(bool hasAccess) { }

	private LocalizedString GetPerformNotification() { }

	private ITargetAction GetSelfOwnerTargetAction() { }

	private ITargetAction GetStrangerTargetAction() { }

	protected virtual ITargetAction GetTargetAction() { }

}

