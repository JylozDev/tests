namespace System.Collections.Immutable;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[DefaultMember("Item")]
[NonVersionable]
[Nullable(0)]
[NullableContext(1)]
internal struct ImmutableArray : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IList<T>, ICollection<T>, IEquatable<ImmutableArray`1<T>>, IList, ICollection, IImmutableArray, IStructuralComparable, IStructuralEquatable, IImmutableList<T>
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableArrayBuilderDebuggerProxy`1))]
	[DefaultMember("Item")]
	[Nullable(0)]
	internal sealed class Builder : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__50 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private T <>2__current; //Field offset: 0x0
			public Builder<T> <>4__this; //Field offset: 0x0
			private int <i>5__2; //Field offset: 0x0

			private override T System.Collections.Generic.IEnumerator<T>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 5
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 43
			}

			[DebuggerHidden]
			public <GetEnumerator>d__50(int <>1__state) { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		private T[] _elements; //Field offset: 0x0
		private int _count; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 26
			 set { } //Length: 344
		}

		public override int Count
		{
			 get { } //Length: 4
			 set { } //Length: 257
		}

		public override T Item
		{
			 get { } //Length: 77
			 set { } //Length: 94
		}

		private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
		{
			private get { } //Length: 3
		}

		internal Builder(int capacity) { }

		internal Builder() { }

		public override void Add(T item) { }

		public void AddRange(Builder<TDerived> items) { }

		[NullableContext(0)]
		public void AddRange(ImmutableArray<TDerived> items) { }

		public void AddRange(ImmutableArray<T> items, int length) { }

		public void AddRange(ImmutableArray<T> items) { }

		public void AddRange(T[] items, int length) { }

		public void AddRange(TDerived[] items) { }

		public void AddRange(T[] items) { }

		public void AddRange(IEnumerable<T> items) { }

		public void AddRange(Builder<T> items) { }

		private void AddRange(TDerived[] items, int length) { }

		public override void Clear() { }

		public override bool Contains(T item) { }

		public override void CopyTo(T[] array, int index) { }

		private void EnsureCapacity(int capacity) { }

		public int get_Capacity() { }

		public override int get_Count() { }

		public override T get_Item(int index) { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__50))]
		public IEnumerator<T> GetEnumerator() { }

		public override int IndexOf(T item) { }

		public int IndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer) { }

		public int IndexOf(T item, int startIndex, int count) { }

		public int IndexOf(T item, int startIndex) { }

		public override void Insert(int index, T item) { }

		public T ItemRef(int index) { }

		public int LastIndexOf(T item, int startIndex, int count) { }

		public int LastIndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer) { }

		public int LastIndexOf(T item, int startIndex) { }

		public int LastIndexOf(T item) { }

		public ImmutableArray<T> MoveToImmutable() { }

		public override bool Remove(T element) { }

		public override void RemoveAt(int index) { }

		public void Reverse() { }

		public void set_Capacity(int value) { }

		public void set_Count(int value) { }

		public override void set_Item(int index, T value) { }

		public void Sort() { }

		public void Sort(Comparison<T> comparison) { }

		public void Sort(IComparer<T> comparer) { }

		public void Sort(int index, int count, IComparer<T> comparer) { }

		private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private static void ThrowIndexOutOfRangeException() { }

		public T[] ToArray() { }

		public ImmutableArray<T> ToImmutable() { }

	}

	[Nullable(0)]
	internal struct Enumerator
	{
		private readonly T[] _array; //Field offset: 0x0
		private int _index; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 42
		}

		internal Enumerator(T[] array) { }

		public T get_Current() { }

		public bool MoveNext() { }

	}

	private class EnumeratorObject : IEnumerator<T>, IEnumerator, IDisposable
	{
		private static readonly IEnumerator<T> s_EmptyEnumerator; //Field offset: 0x0
		private readonly T[] _array; //Field offset: 0x0
		private int _index; //Field offset: 0x0

		public override T Current
		{
			 get { } //Length: 120
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 165
		}

		private static EnumeratorObject() { }

		private EnumeratorObject(T[] array) { }

		internal static IEnumerator<T> Create(T[] array) { }

		public override void Dispose() { }

		public override T get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public static readonly ImmutableArray<T> Empty; //Field offset: 0x0
	[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal T[] array; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string DebuggerDisplay
	{
		private get { } //Length: 359
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public bool IsDefault
	{
		 get { } //Length: 8
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public bool IsDefaultOrEmpty
	{
		 get { } //Length: 19
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public bool IsEmpty
	{
		[NonVersionable]
		 get { } //Length: 29
	}

	public T Item
	{
		[NonVersionable]
		 get { } //Length: 42
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public int Length
	{
		[NonVersionable]
		 get { } //Length: 25
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override int System.Collections.Generic.ICollection<T>.Count
	{
		private get { } //Length: 171
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		private get { } //Length: 3
	}

	private override T System.Collections.Generic.IList<T>.Item
	{
		private get { } //Length: 197
		private set { } //Length: 57
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override int System.Collections.Generic.IReadOnlyCollection<T>.Count
	{
		private get { } //Length: 171
	}

	private override T System.Collections.Generic.IReadOnlyList<T>.Item
	{
		private get { } //Length: 197
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override int System.Collections.ICollection.Count
	{
		private get { } //Length: 171
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		private get { } //Length: 3
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override object System.Collections.ICollection.SyncRoot
	{
		private get { } //Length: 57
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override bool System.Collections.IList.IsFixedSize
	{
		private get { } //Length: 3
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override bool System.Collections.IList.IsReadOnly
	{
		private get { } //Length: 3
	}

	[Nullable(2)]
	private override object System.Collections.IList.Item
	{
		private get { } //Length: 244
		private set { } //Length: 57
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Nullable(2)]
	private override Array System.Collections.Immutable.IImmutableArray.Array
	{
		private get { } //Length: 4
	}

	private static ImmutableArray`1() { }

	internal ImmutableArray`1(T[] items) { }

	public ImmutableArray<T> Add(T item) { }

	public ImmutableArray<T> AddRange(IEnumerable<T> items) { }

	public ImmutableArray<T> AddRange(ImmutableArray<T> items) { }

	[NullableContext(0)]
	public ImmutableArray<TOther> As() { }

	public ReadOnlyMemory<T> AsMemory() { }

	public ReadOnlySpan<T> AsSpan() { }

	[NullableContext(0)]
	public ImmutableArray<TOther> CastArray() { }

	[NullableContext(0)]
	public static ImmutableArray<T> CastUp(ImmutableArray<TDerived> items) { }

	public ImmutableArray<T> Clear() { }

	public override bool Contains(T item) { }

	public void CopyTo(int sourceIndex, T[] destination, int destinationIndex, int length) { }

	public override void CopyTo(T[] destination, int destinationIndex) { }

	public void CopyTo(T[] destination) { }

	[NonVersionable]
	public override bool Equals(ImmutableArray<T> other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	private string get_DebuggerDisplay() { }

	public bool get_IsDefault() { }

	public bool get_IsDefaultOrEmpty() { }

	[NonVersionable]
	public bool get_IsEmpty() { }

	[NonVersionable]
	public T get_Item(int index) { }

	[NonVersionable]
	public int get_Length() { }

	[NullableContext(0)]
	public Enumerator<T> GetEnumerator() { }

	public virtual int GetHashCode() { }

	public override int IndexOf(T item) { }

	public int IndexOf(T item, int startIndex, IEqualityComparer<T> equalityComparer) { }

	public int IndexOf(T item, int startIndex) { }

	public int IndexOf(T item, int startIndex, int count) { }

	public override int IndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer) { }

	public ImmutableArray<T> Insert(int index, T item) { }

	public ImmutableArray<T> InsertRange(int index, ImmutableArray<T> items) { }

	public ImmutableArray<T> InsertRange(int index, IEnumerable<T> items) { }

	public T ItemRef(int index) { }

	public override int LastIndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer) { }

	public int LastIndexOf(T item) { }

	public int LastIndexOf(T item, int startIndex) { }

	public int LastIndexOf(T item, int startIndex, int count) { }

	public IEnumerable<TResult> OfType() { }

	public static bool op_Equality(Nullable<ImmutableArray`1<T>> left, Nullable<ImmutableArray`1<T>> right) { }

	[NonVersionable]
	public static bool op_Equality(ImmutableArray<T> left, ImmutableArray<T> right) { }

	[NonVersionable]
	public static bool op_Inequality(ImmutableArray<T> left, ImmutableArray<T> right) { }

	public static bool op_Inequality(Nullable<ImmutableArray`1<T>> left, Nullable<ImmutableArray`1<T>> right) { }

	public ImmutableArray<T> Remove(T item, IEqualityComparer<T> equalityComparer) { }

	public ImmutableArray<T> Remove(T item) { }

	public ImmutableArray<T> RemoveAll(Predicate<T> match) { }

	public ImmutableArray<T> RemoveAt(int index) { }

	private ImmutableArray<T> RemoveAtRange(ICollection<Int32> indicesToRemove) { }

	public ImmutableArray<T> RemoveRange(IEnumerable<T> items) { }

	public ImmutableArray<T> RemoveRange(int index, int length) { }

	public ImmutableArray<T> RemoveRange(ImmutableArray<T> items) { }

	public ImmutableArray<T> RemoveRange(ImmutableArray<T> items, IEqualityComparer<T> equalityComparer) { }

	public ImmutableArray<T> RemoveRange(IEnumerable<T> items, IEqualityComparer<T> equalityComparer) { }

	public ImmutableArray<T> Replace(T oldValue, T newValue, IEqualityComparer<T> equalityComparer) { }

	public ImmutableArray<T> Replace(T oldValue, T newValue) { }

	public ImmutableArray<T> SetItem(int index, T item) { }

	public ImmutableArray<T> Sort() { }

	public ImmutableArray<T> Sort(IComparer<T> comparer) { }

	public ImmutableArray<T> Sort(int index, int count, IComparer<T> comparer) { }

	public ImmutableArray<T> Sort(Comparison<T> comparison) { }

	private override void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private override void System.Collections.Generic.ICollection<T>.Clear() { }

	private override int System.Collections.Generic.ICollection<T>.get_Count() { }

	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<T>.Remove(T item) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override T System.Collections.Generic.IList<T>.get_Item(int index) { }

	private override void System.Collections.Generic.IList<T>.Insert(int index, T item) { }

	private override void System.Collections.Generic.IList<T>.RemoveAt(int index) { }

	private override void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }

	private override int System.Collections.Generic.IReadOnlyCollection<T>.get_Count() { }

	private override T System.Collections.Generic.IReadOnlyList<T>.get_Item(int index) { }

	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private override int System.Collections.ICollection.get_Count() { }

	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	private override object System.Collections.ICollection.get_SyncRoot() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override int System.Collections.IList.Add(object value) { }

	private override void System.Collections.IList.Clear() { }

	private override bool System.Collections.IList.Contains(object value) { }

	private override bool System.Collections.IList.get_IsFixedSize() { }

	private override bool System.Collections.IList.get_IsReadOnly() { }

	private override object System.Collections.IList.get_Item(int index) { }

	private override int System.Collections.IList.IndexOf(object value) { }

	private override void System.Collections.IList.Insert(int index, object value) { }

	private override void System.Collections.IList.Remove(object value) { }

	private override void System.Collections.IList.RemoveAt(int index) { }

	private override void System.Collections.IList.set_Item(int index, object value) { }

	private override Array System.Collections.Immutable.IImmutableArray.get_Array() { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.Add(T value) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.AddRange(IEnumerable<T> items) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.Clear() { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.Insert(int index, T element) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.InsertRange(int index, IEnumerable<T> items) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.Remove(T value, IEqualityComparer<T> equalityComparer) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.RemoveAll(Predicate<T> match) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.RemoveAt(int index) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.RemoveRange(IEnumerable<T> items, IEqualityComparer<T> equalityComparer) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.RemoveRange(int index, int count) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.Replace(T oldValue, T newValue, IEqualityComparer<T> equalityComparer) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.SetItem(int index, T value) { }

	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	private void ThrowInvalidOperationIfNotInitialized() { }

	internal void ThrowNullRefIfNotInitialized() { }

	public Builder<T> ToBuilder() { }

}

