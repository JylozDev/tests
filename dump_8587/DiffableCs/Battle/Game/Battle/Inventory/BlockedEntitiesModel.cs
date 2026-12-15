namespace Game.Battle.Inventory;

public class BlockedEntitiesModel
{
	private readonly Dictionary<Int32, Byte> _entities; //Field offset: 0x10
	private readonly Queue<ValueTuple`2<Int64, Int32>> _timeline; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 60
	}

	public long Peek
	{
		 get { } //Length: 79
	}

	public BlockedEntitiesModel() { }

	public void AddBlock(int entityId) { }

	public void Dequeue() { }

	public int get_Count() { }

	public long get_Peek() { }

	public bool IsBlocked(int entityId) { }

	public void RemoveBlock(int entityId) { }

	public void RemoveBlockByTime(long tickIndex, int entityId) { }

}

