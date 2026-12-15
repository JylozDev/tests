namespace Framework.Replication.Enum;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public abstract class ReadOnlyEnum : IEnum<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{
	private readonly List<T> _items; //Field offset: 0x0
	private readonly Dictionary<String, T> _idsCache; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 26
	}

	private override IEnumerable<String> Framework.Replication.Enum.IEnum<T>.Keys
	{
		private get { } //Length: 42
	}

	public override T Item
	{
		 get { } //Length: 42
	}

	public override T Item
	{
		 get { } //Length: 42
	}

	public KeyCollection<String, T> Keys
	{
		 get { } //Length: 42
	}

	protected ReadOnlyEnum`1() { }

	protected void AddItem(T item) { }

	private override IEnumerable<String> Framework.Replication.Enum.IEnum<T>.get_Keys() { }

	public override int get_Count() { }

	public override T get_Item(int index) { }

	public override T get_Item(string key) { }

	public KeyCollection<String, T> get_Keys() { }

	public Enumerator<T> GetEnumerator() { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryFromId(string id, out T item) { }

	public override bool TryFromIndex(int index, out T item) { }

}

