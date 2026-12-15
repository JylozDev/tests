namespace Models.Models.SubscribeEntities;

public class SubscribeEntitiesModel
{
	public const int Limit = 4; //Field offset: 0x0
	private readonly ILinkedQueue<Int32> _ids; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HashSet<Int32> <Added>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly HashSet<Int32> <Removed>k__BackingField; //Field offset: 0x20

	public HashSet<Int32> Added
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Count
	{
		 get { } //Length: 70
	}

	public int First
	{
		 get { } //Length: 73
	}

	public HashSet<Int32> Removed
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SubscribeEntitiesModel() { }

	public void Add(int entityId) { }

	public void Clear() { }

	public bool Contains(int entityId) { }

	[CompilerGenerated]
	public HashSet<Int32> get_Added() { }

	public int get_Count() { }

	public int get_First() { }

	[CompilerGenerated]
	public HashSet<Int32> get_Removed() { }

	public Enumerator<Int32> GetEnumerator() { }

	public void Remove(int entityId) { }

}

