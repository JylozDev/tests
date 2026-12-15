namespace Game.Battle.Entities.KinematicObjectsController.Updaters;

public class KinematicObjectsControllerTargetProvider : TargetProvider
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly KinematicObjectsControllerModel _kinematicObjectsController; //Field offset: 0x28
	private readonly BattleModel _battleModel; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38
	private readonly KinematicObjectsControllerTargetActions _actions; //Field offset: 0x40
	private readonly Options _options; //Field offset: 0x48
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x60
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x68

	public KinematicObjectsControllerTargetProvider(KinematicObjectsControllerModel kinematicObjectsController, BattleModel battleModel, KinematicObjectsControllerTargetActions actions, BattleScreenContent content, PlotSlotModel plotSlotModel) { }

	protected virtual ITargetAction GetTargetAction() { }

}

