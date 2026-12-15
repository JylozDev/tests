namespace Sentry.Internal;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal struct HashableGrowableArray : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IEquatable<HashableGrowableArray`1<T>>
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private GrowableArray<T> _items; //Field offset: 0x0
	private int _hashCode; //Field offset: 0x0
	private bool _sealed; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 112
	}

	public override T Item
	{
		 get { } //Length: 261
		 set { } //Length: 341
	}

	public HashableGrowableArray`1(int capacity) { }

	public void Add(T item) { }

	public override bool Equals(HashableGrowableArray<T> other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override int get_Count() { }

	public override T get_Item(int index) { }

	public override IEnumerator<T> GetEnumerator() { }

	public virtual int GetHashCode() { }

	public void Seal() { }

	public void set_Item(int index, T value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public void Trim(int maxWaste) { }

}

