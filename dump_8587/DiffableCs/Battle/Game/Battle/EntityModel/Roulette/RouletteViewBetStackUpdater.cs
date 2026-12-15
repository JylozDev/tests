namespace Game.Battle.EntityModel.Roulette;

public class RouletteViewBetStackUpdater : IUpdater
{
	private readonly RouletteBetView _betView; //Field offset: 0x10
	private readonly RouletteChipsStackModel _stackModel; //Field offset: 0x18
	private readonly RouletteChipViewDescriptions _rouletteChipViewDescriptions; //Field offset: 0x20
	private readonly RouletteViewDescriptions _viewDescriptions; //Field offset: 0x28
	private readonly Vector3 _betPosition; //Field offset: 0x30
	private readonly List<IDisposableContent`1<ChipView>> _chipContents; //Field offset: 0x40
	private readonly Int32[] _wasCounts; //Field offset: 0x48
	private IDisposableContent<Transform> _myChipMarkerContent; //Field offset: 0x50
	private IDisposableContent<RouletteDollyView> _dollyMarkerContent; //Field offset: 0x58
	private bool _wasMyBet; //Field offset: 0x60
	private bool _needDolly; //Field offset: 0x61

	public RouletteViewBetStackUpdater(RouletteBetView betView, RouletteChipsStackModel stackModel, BattleScreenContent battleScreenContent, RegisterDisposable registerDisposable) { }

	private void ClearChipViews() { }

	private Vector3 GetNoisedOffset(RouletteChipDescription chipDescription, int chipIndexInStack, float stackBaseRotation) { }

	private bool HasChanges() { }

	private void RedrawChipViews() { }

	public override void Update() { }

	private void UpdateChanges() { }

}

