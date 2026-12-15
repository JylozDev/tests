namespace Game.Battle.Map;

public class MapObjectivesPlayerPrefsUpdater : IUpdater
{
	private readonly MapObjectivesModel _objectivesModel; //Field offset: 0x10
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x18
	private bool _wasObjectivesPanelVisible; //Field offset: 0x20

	public MapObjectivesPlayerPrefsUpdater(MapObjectivesModel objectivesModel, PlayerPrefsModel playerPrefsModel) { }

	public override void Update() { }

}

