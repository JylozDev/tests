namespace System.Collections.Immutable;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy`1))]
[Nullable(0)]
[NullableContext(1)]
internal sealed class ImmutableHashSet : IImmutableSet<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, IHashKeyCollection<T>, ICollection<T>, ISet<T>, ICollection, IStrongEnumerable<T, Enumerator<T>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__89_0(KeyValuePair<Int32, HashBucket<T>> kv) { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[Nullable(0)]
	internal sealed class Builder : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ISet<T>, ICollection<T>
	{
		private SortedInt32KeyNode<HashBucket<T>> _root; //Field offset: 0x0
		private IEqualityComparer<T> _equalityComparer; //Field offset: 0x0
		private readonly IEqualityComparer<HashBucket<T>> _hashBucketEqualityComparer; //Field offset: 0x0
		private int _count; //Field offset: 0x0
		private ImmutableHashSet<T> _immutable; //Field offset: 0x0
		private int _version; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 4
		}

		public IEqualityComparer<T> KeyComparer
		{
			 get { } //Length: 5
			 set { } //Length: 519
		}

		[Nullable(0)]
		private MutationInput<T> Origin
		{
			private get { } //Length: 131
		}

		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0})]
		private SortedInt32KeyNode<HashBucket<T>> Root
		{
			private get { } //Length: 5
			private set { } //Length: 61
		}

		private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
		{
			private get { } //Length: 3
		}

		internal int Version
		{
			internal get { } //Length: 4
		}

		internal Builder(ImmutableHashSet<T> set) { }

		public override bool Add(T item) { }

		private void Apply(MutationResult<T> result) { }

		public override void Clear() { }

		public override bool Contains(T item) { }

		public override void ExceptWith(IEnumerable<T> other) { }

		public override int get_Count() { }

		public IEqualityComparer<T> get_KeyComparer() { }

		private MutationInput<T> get_Origin() { }

		private SortedInt32KeyNode<HashBucket<T>> get_Root() { }

		internal int get_Version() { }

		[NullableContext(0)]
		public Enumerator<T> GetEnumerator() { }

		public override void IntersectWith(IEnumerable<T> other) { }

		public override bool IsProperSubsetOf(IEnumerable<T> other) { }

		public override bool IsProperSupersetOf(IEnumerable<T> other) { }

		public override bool IsSubsetOf(IEnumerable<T> other) { }

		public override bool IsSupersetOf(IEnumerable<T> other) { }

		public override bool Overlaps(IEnumerable<T> other) { }

		public override bool Remove(T item) { }

		public void set_KeyComparer(IEqualityComparer<T> value) { }

		private void set_Root(SortedInt32KeyNode<HashBucket<T>> value) { }

		public override bool SetEquals(IEnumerable<T> other) { }

		public override void SymmetricExceptWith(IEnumerable<T> other) { }

		private override void System.Collections.Generic.ICollection<T>.Add(T item) { }

		private override void System.Collections.Generic.ICollection<T>.CopyTo(T[] array, int arrayIndex) { }

		private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public ImmutableHashSet<T> ToImmutable() { }

		public bool TryGetValue(T equalValue, out T actualValue) { }

		public override void UnionWith(IEnumerable<T> other) { }

	}

	private enum CountType : int
	{
		Adjustment = 0,
		FinalValue = 1,
	}

	[NullableContext(0)]
	internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable, IStrongEnumerator<T>
	{
		private readonly Builder<T> _builder; //Field offset: 0x0
		private Enumerator<HashBucket<T>> _mapEnumerator; //Field offset: 0x0
		private Enumerator<T> _bucketEnumerator; //Field offset: 0x0
		private int _enumeratingBuilderVersion; //Field offset: 0x0

		[Nullable(1)]
		public override T Current
		{
			[NullableContext(1)]
			 get { } //Length: 492
		}

		[Nullable(2)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 253
		}

		internal Enumerator(SortedInt32KeyNode<HashBucket<T>> root, Builder<T> builder = null) { }

		public override void Dispose() { }

		[NullableContext(1)]
		public override T get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private void ThrowIfChanged() { }

	}

	[IsReadOnly]
	[NullableContext(0)]
	public struct HashBucket
	{
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			private enum Position : int
			{
				BeforeFirst = 0,
				First = 1,
				Additional = 2,
				End = 3,
			}

			private readonly HashBucket<T> _bucket; //Field offset: 0x0
			private bool _disposed; //Field offset: 0x0
			private Position<T> _currentPosition; //Field offset: 0x0
			private Enumerator<T> _additionalEnumerator; //Field offset: 0x0

			[Nullable(1)]
			public override T Current
			{
				[NullableContext(1)]
				 get { } //Length: 773
			}

			[Nullable(2)]
			private override object System.Collections.IEnumerator.Current
			{
				private get { } //Length: 253
			}

			internal Enumerator(HashBucket<T> bucket) { }

			public override void Dispose() { }

			[NullableContext(1)]
			public override T get_Current() { }

			public override bool MoveNext() { }

			public override void Reset() { }

			private override object System.Collections.IEnumerator.get_Current() { }

			private void ThrowIfDisposed() { }

		}

		private readonly T _firstValue; //Field offset: 0x0
		private readonly Node<T> _additionalElements; //Field offset: 0x0

		internal bool IsEmpty
		{
			internal get { } //Length: 73
		}

		private HashBucket(T firstElement, Node<T> additionalElements = null) { }

		internal HashBucket<T> Add(T value, IEqualityComparer<T> valueComparer, out OperationResult<T> result) { }

		[NullableContext(1)]
		internal bool Contains(T value, IEqualityComparer<T> valueComparer) { }

		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		internal bool EqualsByRef(HashBucket<T> other) { }

		internal bool EqualsByValue(HashBucket<T> other, IEqualityComparer<T> valueComparer) { }

		internal void Freeze() { }

		internal bool get_IsEmpty() { }

		public Enumerator<T> GetEnumerator() { }

		public virtual int GetHashCode() { }

		internal HashBucket<T> Remove(T value, IEqualityComparer<T> equalityComparer, out OperationResult<T> result) { }

		[NullableContext(1)]
		internal bool TryExchange(T value, IEqualityComparer<T> valueComparer, out T existingValue) { }

	}

	private class HashBucketByRefEqualityComparer : IEqualityComparer<HashBucket<T>>
	{
		private static readonly IEqualityComparer<HashBucket<T>> s_defaultInstance; //Field offset: 0x0

		internal static IEqualityComparer<HashBucket<T>> DefaultInstance
		{
			internal get { } //Length: 153
		}

		private static HashBucketByRefEqualityComparer() { }

		private HashBucketByRefEqualityComparer() { }

		public override bool Equals(HashBucket<T> x, HashBucket<T> y) { }

		internal static IEqualityComparer<HashBucket<T>> get_DefaultInstance() { }

		public override int GetHashCode(HashBucket<T> obj) { }

	}

	private class HashBucketByValueEqualityComparer : IEqualityComparer<HashBucket<T>>
	{
		private static readonly IEqualityComparer<HashBucket<T>> s_defaultInstance; //Field offset: 0x0
		private readonly IEqualityComparer<T> _valueComparer; //Field offset: 0x0

		internal static IEqualityComparer<HashBucket<T>> DefaultInstance
		{
			internal get { } //Length: 153
		}

		private static HashBucketByValueEqualityComparer() { }

		internal HashBucketByValueEqualityComparer(IEqualityComparer<T> valueComparer) { }

		public override bool Equals(HashBucket<T> x, HashBucket<T> y) { }

		internal static IEqualityComparer<HashBucket<T>> get_DefaultInstance() { }

		public override int GetHashCode(HashBucket<T> obj) { }

	}

	[IsReadOnly]
	private struct MutationInput
	{
		private readonly SortedInt32KeyNode<HashBucket<T>> _root; //Field offset: 0x0
		private readonly IEqualityComparer<T> _equalityComparer; //Field offset: 0x0
		private readonly int _count; //Field offset: 0x0
		private readonly IEqualityComparer<HashBucket<T>> _hashBucketEqualityComparer; //Field offset: 0x0

		internal int Count
		{
			internal get { } //Length: 95
		}

		internal IEqualityComparer<T> EqualityComparer
		{
			internal get { } //Length: 5
		}

		internal IEqualityComparer<HashBucket<T>> HashBucketEqualityComparer
		{
			internal get { } //Length: 5
		}

		internal SortedInt32KeyNode<HashBucket<T>> Root
		{
			internal get { } //Length: 4
		}

		internal MutationInput(ImmutableHashSet<T> set) { }

		internal MutationInput(SortedInt32KeyNode<HashBucket<T>> root, IEqualityComparer<T> equalityComparer, IEqualityComparer<HashBucket<T>> hashBucketEqualityComparer, int count) { }

		internal int get_Count() { }

		internal IEqualityComparer<T> get_EqualityComparer() { }

		internal IEqualityComparer<HashBucket<T>> get_HashBucketEqualityComparer() { }

		internal SortedInt32KeyNode<HashBucket<T>> get_Root() { }

	}

	[IsReadOnly]
	private struct MutationResult
	{
		private readonly SortedInt32KeyNode<HashBucket<T>> _root; //Field offset: 0x0
		private readonly int _count; //Field offset: 0x0
		private readonly CountType<T> _countType; //Field offset: 0x0

		internal int Count
		{
			internal get { } //Length: 4
		}

		internal CountType<T> CountType
		{
			internal get { } //Length: 4
		}

		internal SortedInt32KeyNode<HashBucket<T>> Root
		{
			internal get { } //Length: 4
		}

		internal MutationResult(SortedInt32KeyNode<HashBucket<T>> root, int count, CountType<T> countType = 0) { }

		internal ImmutableHashSet<T> Finalize(ImmutableHashSet<T> priorSet) { }

		internal int get_Count() { }

		internal CountType<T> get_CountType() { }

		internal SortedInt32KeyNode<HashBucket<T>> get_Root() { }

	}

	[IsReadOnly]
	private struct NodeEnumerable : IEnumerable<T>, IEnumerable
	{
		private readonly SortedInt32KeyNode<HashBucket<T>> _root; //Field offset: 0x0

		internal NodeEnumerable(SortedInt32KeyNode<HashBucket<T>> root) { }

		public Enumerator<T> GetEnumerator() { }

		[ExcludeFromCodeCoverage]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[ExcludeFromCodeCoverage]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[NullableContext(0)]
	public enum OperationResult : int
	{
		SizeChanged = 0,
		NoChangeRequired = 1,
	}

	public static readonly ImmutableHashSet<T> Empty; //Field offset: 0x0
	private static readonly Action<KeyValuePair`2<Int32, HashBucket<T>>> s_FreezeBucketAction; //Field offset: 0x0
	private readonly IEqualityComparer<T> _equalityComparer; //Field offset: 0x0
	private readonly int _count; //Field offset: 0x0
	private readonly SortedInt32KeyNode<HashBucket<T>> _root; //Field offset: 0x0
	private readonly IEqualityComparer<HashBucket<T>> _hashBucketEqualityComparer; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 4
	}

	public bool IsEmpty
	{
		 get { } //Length: 38
	}

	public override IEqualityComparer<T> KeyComparer
	{
		 get { } //Length: 5
	}

	[Nullable(0)]
	private MutationInput<T> Origin
	{
		private get { } //Length: 51
	}

	internal IBinaryTree Root
	{
		internal get { } //Length: 5
	}

	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		private get { } //Length: 3
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		private get { } //Length: 3
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private override object System.Collections.ICollection.SyncRoot
	{
		private get { } //Length: 4
	}

	private static ImmutableHashSet`1() { }

	internal ImmutableHashSet`1(IEqualityComparer<T> equalityComparer) { }

	private ImmutableHashSet`1(SortedInt32KeyNode<HashBucket<T>> root, IEqualityComparer<T> equalityComparer, int count) { }

	private static MutationResult<T> Add(T item, MutationInput<T> origin) { }

	public ImmutableHashSet<T> Add(T item) { }

	public ImmutableHashSet<T> Clear() { }

	public override bool Contains(T item) { }

	private static bool Contains(T item, MutationInput<T> origin) { }

	public ImmutableHashSet<T> Except(IEnumerable<T> other) { }

	private static MutationResult<T> Except(IEnumerable<T> other, IEqualityComparer<T> equalityComparer, IEqualityComparer<HashBucket<T>> hashBucketEqualityComparer, SortedInt32KeyNode<HashBucket<T>> root) { }

	public override int get_Count() { }

	public bool get_IsEmpty() { }

	public override IEqualityComparer<T> get_KeyComparer() { }

	private MutationInput<T> get_Origin() { }

	internal IBinaryTree get_Root() { }

	[NullableContext(0)]
	public override Enumerator<T> GetEnumerator() { }

	private static IEqualityComparer<HashBucket<T>> GetHashBucketEqualityComparer(IEqualityComparer<T> valueComparer) { }

	private static MutationResult<T> Intersect(IEnumerable<T> other, MutationInput<T> origin) { }

	public ImmutableHashSet<T> Intersect(IEnumerable<T> other) { }

	private static bool IsProperSubsetOf(IEnumerable<T> other, MutationInput<T> origin) { }

	public override bool IsProperSubsetOf(IEnumerable<T> other) { }

	public override bool IsProperSupersetOf(IEnumerable<T> other) { }

	private static bool IsProperSupersetOf(IEnumerable<T> other, MutationInput<T> origin) { }

	public override bool IsSubsetOf(IEnumerable<T> other) { }

	private static bool IsSubsetOf(IEnumerable<T> other, MutationInput<T> origin) { }

	public override bool IsSupersetOf(IEnumerable<T> other) { }

	private static bool IsSupersetOf(IEnumerable<T> other, MutationInput<T> origin) { }

	public override bool Overlaps(IEnumerable<T> other) { }

	private static bool Overlaps(IEnumerable<T> other, MutationInput<T> origin) { }

	public ImmutableHashSet<T> Remove(T item) { }

	private static MutationResult<T> Remove(T item, MutationInput<T> origin) { }

	private static bool SetEquals(IEnumerable<T> other, MutationInput<T> origin) { }

	public override bool SetEquals(IEnumerable<T> other) { }

	private static MutationResult<T> SymmetricExcept(IEnumerable<T> other, MutationInput<T> origin) { }

	public ImmutableHashSet<T> SymmetricExcept(IEnumerable<T> other) { }

	private override void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private override void System.Collections.Generic.ICollection<T>.Clear() { }

	private override void System.Collections.Generic.ICollection<T>.CopyTo(T[] array, int arrayIndex) { }

	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<T>.Remove(T item) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override bool System.Collections.Generic.ISet<T>.Add(T item) { }

	private override void System.Collections.Generic.ISet<T>.ExceptWith(IEnumerable<T> other) { }

	private override void System.Collections.Generic.ISet<T>.IntersectWith(IEnumerable<T> other) { }

	private override void System.Collections.Generic.ISet<T>.SymmetricExceptWith(IEnumerable<T> other) { }

	private override void System.Collections.Generic.ISet<T>.UnionWith(IEnumerable<T> other) { }

	private override void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	private override object System.Collections.ICollection.get_SyncRoot() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.Add(T item) { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.Clear() { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.Except(IEnumerable<T> other) { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.Intersect(IEnumerable<T> other) { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.Remove(T item) { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.SymmetricExcept(IEnumerable<T> other) { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.Union(IEnumerable<T> other) { }

	public Builder<T> ToBuilder() { }

	public override bool TryGetValue(T equalValue, out T actualValue) { }

	public ImmutableHashSet<T> Union(IEnumerable<T> other) { }

	private static MutationResult<T> Union(IEnumerable<T> other, MutationInput<T> origin) { }

	private ImmutableHashSet<T> Union(IEnumerable<T> items, bool avoidWithComparer) { }

	private static SortedInt32KeyNode<HashBucket<T>> UpdateRoot(SortedInt32KeyNode<HashBucket<T>> root, int hashCode, IEqualityComparer<HashBucket<T>> hashBucketEqualityComparer, HashBucket<T> newBucket) { }

	public ImmutableHashSet<T> WithComparer(IEqualityComparer<T> equalityComparer) { }

	private static ImmutableHashSet<T> Wrap(SortedInt32KeyNode<HashBucket<T>> root, IEqualityComparer<T> equalityComparer, int count) { }

	private ImmutableHashSet<T> Wrap(SortedInt32KeyNode<HashBucket<T>> root, int adjustedCountIfDifferentRoot) { }

}

