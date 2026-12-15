namespace System.Collections.Generic.Enumerable;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal struct EnumerableIList : IEnumerableIList<T>, IEnumerable<T>, IEnumerable, IList<T>, ICollection<T>
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public static EnumerableIList<T> Empty; //Field offset: 0x0
	private readonly IList<T> _list; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 86
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 89
	}

	public override T Item
	{
		 get { } //Length: 99
		 set { } //Length: 121
	}

	private static EnumerableIList`1() { }

	public EnumerableIList`1(IList<T> list) { }

	public override void Add(T item) { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override T get_Item(int index) { }

	public override EnumeratorIList<T> GetEnumerator() { }

	public override int IndexOf(T item) { }

	public override void Insert(int index, T item) { }

	public static EnumerableIList<T> op_Implicit(T[] array) { }

	public static EnumerableIList<T> op_Implicit(List<T> list) { }

	public override bool Remove(T item) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, T value) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

