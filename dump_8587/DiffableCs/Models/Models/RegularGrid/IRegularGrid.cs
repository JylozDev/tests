namespace Models.RegularGrid;

public interface IRegularGrid
{

	public int CellSize
	{
		 get { } //Length: 0
	}

	public bool IsCanFindNewEntities
	{
		 get { } //Length: 0
	}

	public int SizeX
	{
		 get { } //Length: 0
	}

	public int SizeY
	{
		 get { } //Length: 0
	}

	public float StartX
	{
		 get { } //Length: 0
	}

	public float StartY
	{
		 get { } //Length: 0
	}

	public void Add(int id, float x, float y) { }

	public void Add(int id, int cellX, int cellY) { }

	public void ClearCanFindNewEntitiesFlag() { }

	public bool Contains(int id) { }

	public void Find(int minCellX, int minCellY, int maxCellX, int maxCellY, List<Int32> searchResult) { }

	public void Find(float minX, float minY, float maxX, float maxY, List<Int32> searchResult) { }

	public void Find(float x, float y, float radius, List<Int32> searchResult) { }

	public int get_CellSize() { }

	public bool get_IsCanFindNewEntities() { }

	public int get_SizeX() { }

	public int get_SizeY() { }

	public float get_StartX() { }

	public float get_StartY() { }

	public ValueTuple<Int32, Int32> GetCellIndexes(float x, float y) { }

	public ValueTuple<Int32, Int32, Int32, Int32> GetCellsBounds(int cellX, int cellY, int radius) { }

	public ValueTuple<Single, Single, Single, Single> GetCoordsBounds(int cellX, int cellY, int radius) { }

	public ValueTuple<Int32, Int32> GetItemCellIndexes(int id) { }

	public void Remove(int id) { }

	public void Update(int id, float x, float y) { }

}

