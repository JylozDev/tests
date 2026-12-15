namespace Game.Battle;

public class RegularGridUpdater : IUpdater
{
	private readonly RegularGrid _regularGrid; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly float _radius; //Field offset: 0x20
	private readonly Action<Int32> _startElement; //Field offset: 0x28
	private readonly Action<Int32> _stopElement; //Field offset: 0x30
	private readonly bool _shouldStopDeleted; //Field offset: 0x38
	private readonly HashSet<Int32> _currentIds; //Field offset: 0x40
	private readonly HashSet<Int32> _resultHashSetIds; //Field offset: 0x48
	private readonly List<Int32> _resultListIds; //Field offset: 0x50
	private readonly List<Int32> _removeIds; //Field offset: 0x58
	private int _cellX; //Field offset: 0x60
	private int _cellY; //Field offset: 0x64

	public RegularGridUpdater(RegularGrid regularGrid, IBattleEntitiesModel battleEntitiesModel, float radius, Action<Int32> startElement, Action<Int32> stopElement, bool shouldStopDeleted, IRegisterDisposable registerDisposable) { }

	private void ClearDeletedIds() { }

	private void Dispose() { }

	public override void Update() { }

	private void UpdateRegularGrid() { }

}

