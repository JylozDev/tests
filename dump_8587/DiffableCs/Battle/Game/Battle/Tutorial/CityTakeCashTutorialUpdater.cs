namespace Game.Battle.Tutorial;

public class CityTakeCashTutorialUpdater : IUpdater
{
	private readonly Vector3 _markerOffset; //Field offset: 0x10
	private readonly TutorialModel _tutorialModel; //Field offset: 0x20
	private readonly BattleModel _battleModel; //Field offset: 0x28
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x30
	private readonly List<IMarkerModel> _markers; //Field offset: 0x38
	private readonly List<IMapMarkerModel> _mapMarkers; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48
	private bool _hasCashItemsCount; //Field offset: 0x49
	private int _cashItemsCount; //Field offset: 0x4C
	private bool _isTakingCashStarted; //Field offset: 0x50
	private BuyerCashLootNodeEntityModel _questLootNode; //Field offset: 0x58

	public CityTakeCashTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel) { }

	private int CountCashItems(PlayerEntityModel player) { }

	private void CreateMarkers(out BuyerCashLootNodeEntityModel buyerCashLootNode) { }

	private bool IsTakingCashFromLootNode(PlayerEntityModel player) { }

	private void RemoveMarkers() { }

	private void ResetState() { }

	public override void Update() { }

}

