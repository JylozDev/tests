namespace Game.Battle.Entities.Door.Updaters;

public class BuilderDoorWithBlindsTargetProvider : TargetProvider
{
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly BattleScreenContent _screenContent; //Field offset: 0x28
	private readonly BuilderDoorEntityModel _entityModel; //Field offset: 0x30
	private readonly WindowBlindsModel _windowBlindsModel; //Field offset: 0x38
	private readonly BuilderDoorWithBlindsTargetActions _actions; //Field offset: 0x40
	private readonly UnityCastTargetSubsystemChecker _checker; //Field offset: 0x48
	private readonly INow _now; //Field offset: 0x50
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x58
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x60
	private TargetCheckerHitResult _targetCheckerHitResult; //Field offset: 0x68

	public BuilderDoorWithBlindsTargetProvider(BattleModel battleModel, BattleScreenContent screenContent, BuilderDoorEntityModel entityModel, WindowBlindsModel windowBlindsModel, BuilderDoorWithBlindsTargetActions actions, UnityCastTargetSubsystemChecker checker, PlotSlotModel plotSlotModel) { }

	private LocalizedString GetDoorActionNotification(bool hasAccess) { }

	private LocalizedString GetPerformNotification() { }

	protected virtual ITargetAction GetTargetAction() { }

	private void PrepareDoorAndBlindsTargetActions() { }

	private void PrepareDoorTargetActions() { }

}

