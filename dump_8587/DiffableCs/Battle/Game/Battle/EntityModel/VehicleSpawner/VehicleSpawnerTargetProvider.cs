namespace Game.Battle.EntityModel.VehicleSpawner;

public class VehicleSpawnerTargetProvider : TargetActionsProvider
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x20
	private readonly BattleModeDescription _battleMode; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly VehicleSpawnerTargetActions _actions; //Field offset: 0x38
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x40

	public VehicleSpawnerTargetProvider(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, VehicleSpawnerTargetActions actions, LocalizationKeys localizationKeys) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

