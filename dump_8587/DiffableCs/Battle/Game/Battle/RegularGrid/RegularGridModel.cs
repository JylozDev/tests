namespace Game.Battle.RegularGrid;

public class RegularGridModel
{
	private readonly float _radius; //Field offset: 0x10
	private readonly Dictionary<Int32, IUpdater> _updaters; //Field offset: 0x18
	private readonly RegularGrid _grid; //Field offset: 0x20
	private int _counter; //Field offset: 0x28

	public RegularGridModel(Vector3 geometricSize, int cellSize, Vector3 center, float radius) { }

	public void Add(IUpdater updater, float x, float y) { }

	public void Find(float x, float y, List<Int32> searchResult) { }

	public ValueTuple<Int32, Int32> GetCellIndexes(float x, float y) { }

	public void Update(List<Int32> updaters) { }

}

