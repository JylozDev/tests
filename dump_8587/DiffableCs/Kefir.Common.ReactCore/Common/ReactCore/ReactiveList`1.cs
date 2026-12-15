namespace Common.ReactCore;

[DefaultMember("Item")]
public class ReactiveList : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReactiveList<T>
{
	private readonly Trigger _cleared; //Field offset: 0x0
	private readonly Trigger<T> _removed; //Field offset: 0x0
	private readonly Trigger<T> _added; //Field offset: 0x0
	private readonly List<T> _data; //Field offset: 0x0

	public override ITrigger<T> Added
	{
		 get { } //Length: 5
	}

	public ITrigger Cleared
	{
		 get { } //Length: 5
	}

	public override int Count
	{
		 get { } //Length: 26
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public override T Item
	{
		 get { } //Length: 42
		 set { } //Length: 42
	}

	public override ITrigger<T> Removed
	{
		 get { } //Length: 5
	}

	public ReactiveList`1() { }

	public ReactiveList`1(int count) { }

	public override void Add(T value) { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	public override ITrigger<T> get_Added() { }

	public ITrigger get_Cleared() { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override T get_Item(int index) { }

	public override ITrigger<T> get_Removed() { }

	public override IEnumerator<T> GetEnumerator() { }

	public override int IndexOf(T item) { }

	public override void Insert(int index, T item) { }

	public override bool Remove(T value) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, T value) { }

	public void Sort(int index, int count, IComparer<T> comparer) { }

	public void Sort(IComparer<T> comparer) { }

	public void Sort() { }

	public void Sort(Comparison<T> comparison) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

