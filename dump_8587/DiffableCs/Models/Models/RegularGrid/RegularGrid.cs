namespace Models.RegularGrid;

public class RegularGrid : IRegularGrid
{
	private class RegularGridCell
	{
		public readonly int X; //Field offset: 0x10
		public readonly int Y; //Field offset: 0x14
		public readonly HashSet<Int32> Items; //Field offset: 0x18
		public int ItemsCount; //Field offset: 0x20

		public RegularGridCell(int x, int y) { }

	}

	private readonly RegularGridCell[] _cells; //Field offset: 0x10
	private readonly Dictionary<Int32, RegularGridCell> _items; //Field offset: 0x18
	private readonly float _cellSizeModifier; //Field offset: 0x20
	private readonly int _sizeX; //Field offset: 0x24
	private readonly int _sizeY; //Field offset: 0x28
	private readonly int _cellSize; //Field offset: 0x2C
	private readonly float _startX; //Field offset: 0x30
	private readonly float _startY; //Field offset: 0x34
	private bool _isCanFindNewEntities; //Field offset: 0x38

	public override int CellSize
	{
		 get { } //Length: 4
	}

	public override bool IsCanFindNewEntities
	{
		 get { } //Length: 5
	}

	public override int SizeX
	{
		 get { } //Length: 4
	}

	public override int SizeY
	{
		 get { } //Length: 4
	}

	public override float StartX
	{
		 get { } //Length: 6
	}

	public override float StartY
	{
		 get { } //Length: 6
	}

	public RegularGrid(Vector3 geometricSize, int cellSize, Vector3 center) { }

	public override void Add(int id, float x, float y) { }

	public override void Add(int id, int cellX, int cellY) { }

	public override void ClearCanFindNewEntitiesFlag() { }

	public override bool Contains(int id) { }

	public override void Find(int minCellX, int minCellY, int maxCellX, int maxCellY, List<Int32> searchResult) { }

	public override void Find(float x, float y, float radius, List<Int32> searchResult) { }

	public override void Find(float minX, float minY, float maxX, float maxY, List<Int32> searchResult) { }

	public override int get_CellSize() { }

	public override bool get_IsCanFindNewEntities() { }

	public override int get_SizeX() { }

	public override int get_SizeY() { }

	public override float get_StartX() { }

	public override float get_StartY() { }

	private int GetCellIndex(float position, float start, int cellsCount) { }

	public override ValueTuple<Int32, Int32> GetCellIndexes(float x, float y) { }

	public override ValueTuple<Int32, Int32, Int32, Int32> GetCellsBounds(int cellX, int cellY, int radius) { }

	public override ValueTuple<Single, Single, Single, Single> GetCoordsBounds(int cellX, int cellY, int radius) { }

	public override ValueTuple<Int32, Int32> GetItemCellIndexes(int id) { }

	private void MarkCanFindNewEntities() { }

	public override void Remove(int id) { }

	public override void Update(int id, float x, float y) { }

}

