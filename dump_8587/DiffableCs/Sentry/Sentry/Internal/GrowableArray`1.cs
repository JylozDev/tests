namespace Sentry.Internal;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal struct GrowableArray : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
{
	[Nullable(0)]
	internal struct GrowableArrayEnumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int cur; //Field offset: 0x0
		private int end; //Field offset: 0x0
		private T[] array; //Field offset: 0x0

		public override T Current
		{
			 get { } //Length: 127
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 214
		}

		internal GrowableArrayEnumerator(GrowableArray<T> growableArray) { }

		public override void Dispose() { }

		public override T get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	private T[] array; //Field offset: 0x0
	private int arrayLength; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 4
	}

	public bool Empty
	{
		 get { } //Length: 8
	}

	public bool EmptyCapacity
	{
		 get { } //Length: 8
	}

	public override T Item
	{
		 get { } //Length: 55
		 set { } //Length: 73
	}

	public T[] UnderlyingArray
	{
		 get { } //Length: 4
	}

	public GrowableArray`1(int initialSize) { }

	public void Add(T item) { }

	public void AddRange(IEnumerable<T> items) { }

	public void Clear() { }

	public GrowableArray<T1> Foreach(Func<T, T1> func) { }

	public override int get_Count() { }

	public bool get_Empty() { }

	public bool get_EmptyCapacity() { }

	public override T get_Item(int index) { }

	public T[] get_UnderlyingArray() { }

	public override IEnumerator<T> GetEnumerator() { }

	public void Insert(int index, T item) { }

	private void Realloc(int minSize) { }

	public void RemoveRange(int index, int count) { }

	public void Reserve(int size) { }

	public bool Search(Key key, int startIndex, Func<Key, T, Int32> compare, ref int index) { }

	public void set_Item(int index, T value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public virtual string ToString() { }

	public void Trim(int maxWaste) { }

}

