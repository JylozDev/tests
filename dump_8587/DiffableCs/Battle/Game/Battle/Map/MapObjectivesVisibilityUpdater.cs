namespace Game.Battle.Map;

public class MapObjectivesVisibilityUpdater : IUpdater
{
	private readonly EnumStateElement<ObjectivesPanelVisibility> _panelVisibilityState; //Field offset: 0x10
	private readonly MapObjectivesModel _objectivesModel; //Field offset: 0x18

	public MapObjectivesVisibilityUpdater(EnumStateElement<ObjectivesPanelVisibility> panelVisibilityState, MapObjectivesModel objectivesModel) { }

	public override void Update() { }

}

