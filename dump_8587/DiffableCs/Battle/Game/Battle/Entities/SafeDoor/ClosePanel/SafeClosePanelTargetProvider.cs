namespace Game.Battle.Entities.SafeDoor.ClosePanel;

public class SafeClosePanelTargetProvider : TargetProvider
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly Dictionary<Int32, KinematicObjectsControllerModel> _kinematicObjectsControllers; //Field offset: 0x28
	private readonly SafeDoorModel _safeDoorModel; //Field offset: 0x30
	private readonly SafeClosePanelTargetActions _actions; //Field offset: 0x38
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x40

	public SafeClosePanelTargetProvider(BattleModel battleModel, SafeDoorModel safeDoorModel, SafeClosePanelTargetActions actions, LocalizationKeys localizationKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

