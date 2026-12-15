namespace Sentry.Internal;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal class AutoClearingList : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	private readonly IList<T> _list; //Field offset: 0x0
	private bool _clearOnNextAdd; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 70
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 73
	}

	public override T Item
	{
		 get { } //Length: 184
		 set { } //Length: 106
	}

	public AutoClearingList`1(IEnumerable<T> initialItems, bool clearOnNextAdd) { }

	public override void Add(T item) { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override T get_Item(int index) { }

	public override IEnumerator<T> GetEnumerator() { }

	public override int IndexOf(T item) { }

	public override void Insert(int index, T item) { }

	public override bool Remove(T item) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, T value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

