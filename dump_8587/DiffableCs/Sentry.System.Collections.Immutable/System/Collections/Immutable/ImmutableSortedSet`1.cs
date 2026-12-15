namespace System.Collections.Immutable;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy`1))]
[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class ImmutableSortedSet : IImmutableSet<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ISortKeyCollection<T>, IReadOnlyList<T>, IList<T>, ICollection<T>, ISet<T>, IList, ICollection, IStrongEnumerable<T, Enumerator<T>>
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableSortedSetBuilderDebuggerProxy`1))]
	[DefaultMember("Item")]
	[Nullable(0)]
	internal sealed class Builder : ISortKeyCollection<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ISet<T>, ICollection<T>, ICollection
	{
		private Node<T> _root; //Field offset: 0x0
		private IComparer<T> _comparer; //Field offset: 0x0
		private ImmutableSortedSet<T> _immutable; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private object _syncRoot; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 75
		}

		public T Item
		{
			 get { } //Length: 166
		}

		public override IComparer<T> KeyComparer
		{
			 get { } //Length: 5
			 set { } //Length: 1058
		}

		[Nullable(2)]
		public T Max
		{
			[NullableContext(2)]
			 get { } //Length: 166
		}

		[Nullable(2)]
		public T Min
		{
			[NullableContext(2)]
			 get { } //Length: 169
		}

		[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
		private Node<T> Root
		{
			private get { } //Length: 5
			private set { } //Length: 61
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
			private get { } //Length: 104
		}

		internal int Version
		{
			internal get { } //Length: 4
		}

		internal Builder(ImmutableSortedSet<T> set) { }

		public override bool Add(T item) { }

		public override void Clear() { }

		public override bool Contains(T item) { }

		public override void ExceptWith(IEnumerable<T> other) { }

		public override int get_Count() { }

		public T get_Item(int index) { }

		public override IComparer<T> get_KeyComparer() { }

		[NullableContext(2)]
		public T get_Max() { }

		[NullableContext(2)]
		public T get_Min() { }

		private Node<T> get_Root() { }

		internal int get_Version() { }

		public Enumerator<T> GetEnumerator() { }

		public override void IntersectWith(IEnumerable<T> other) { }

		public override bool IsProperSubsetOf(IEnumerable<T> other) { }

		public override bool IsProperSupersetOf(IEnumerable<T> other) { }

		public override bool IsSubsetOf(IEnumerable<T> other) { }

		public override bool IsSupersetOf(IEnumerable<T> other) { }

		public T ItemRef(int index) { }

		public override bool Overlaps(IEnumerable<T> other) { }

		public override bool Remove(T item) { }

		public IEnumerable<T> Reverse() { }

		public void set_KeyComparer(IComparer<T> value) { }

		private void set_Root(Node<T> value) { }

		public override bool SetEquals(IEnumerable<T> other) { }

		public override void SymmetricExceptWith(IEnumerable<T> other) { }

		private override void System.Collections.Generic.ICollection<T>.Add(T item) { }

		private override void System.Collections.Generic.ICollection<T>.CopyTo(T[] array, int arrayIndex) { }

		private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private override void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		private override object System.Collections.ICollection.get_SyncRoot() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public ImmutableSortedSet<T> ToImmutable() { }

		public bool TryGetValue(T equalValue, out T actualValue) { }

		public override void UnionWith(IEnumerable<T> other) { }

	}

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[NullableContext(0)]
	internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable, ISecurePooledObjectUser, IStrongEnumerator<T>
	{
		private static readonly SecureObjectPool<Stack`1<RefAsValueType`1<Node<T>>>, Enumerator<T>> s_enumeratingStacks; //Field offset: 0x0
		private readonly Builder<T> _builder; //Field offset: 0x0
		private readonly int _poolUserId; //Field offset: 0x0
		private readonly bool _reverse; //Field offset: 0x0
		private Node<T> _root; //Field offset: 0x0
		private SecurePooledObject<Stack`1<RefAsValueType`1<Node<T>>>> _stack; //Field offset: 0x0
		private Node<T> _current; //Field offset: 0x0
		private int _enumeratingBuilderVersion; //Field offset: 0x0

		[Nullable(1)]
		public override T Current
		{
			[NullableContext(1)]
			 get { } //Length: 457
		}

		[Nullable(2)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 331
		}

		private override int System.Collections.Immutable.ISecurePooledObjectUser.PoolUserId
		{
			private get { } //Length: 4
		}

		private static Enumerator() { }

		internal Enumerator(Node<T> root, Builder<T> builder = null, bool reverse = false) { }

		public override void Dispose() { }

		[NullableContext(1)]
		public override T get_Current() { }

		public override bool MoveNext() { }

		private void PushNext(Node<T> node) { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override int System.Collections.Immutable.ISecurePooledObjectUser.get_PoolUserId() { }

		private void ThrowIfChanged() { }

		private void ThrowIfDisposed() { }

	}

	[DebuggerDisplay("{_key}")]
	[DefaultMember("Item")]
	[Nullable(0)]
	public sealed class Node : IBinaryTree<T>, IBinaryTree, IEnumerable<T>, IEnumerable
	{
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
		internal static readonly Node<T> EmptyNode; //Field offset: 0x0
		private readonly T _key; //Field offset: 0x0
		private bool _frozen; //Field offset: 0x0
		private byte _height; //Field offset: 0x0
		private int _count; //Field offset: 0x0
		private Node<T> _left; //Field offset: 0x0
		private Node<T> _right; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 41
		}

		public override int Height
		{
			 get { } //Length: 42
		}

		public override bool IsEmpty
		{
			 get { } //Length: 49
		}

		internal T Item
		{
			internal get { } //Length: 618
		}

		internal T Key
		{
			internal get { } //Length: 172
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 0})]
		public Node<T> Left
		{
			 get { } //Length: 45
		}

		[Nullable(2)]
		internal T Max
		{
			[NullableContext(2)]
			internal get { } //Length: 439
		}

		[Nullable(2)]
		internal T Min
		{
			[NullableContext(2)]
			internal get { } //Length: 439
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 0})]
		public Node<T> Right
		{
			 get { } //Length: 45
		}

		[Nullable(2)]
		private override IBinaryTree System.Collections.Immutable.IBinaryTree.Left
		{
			private get { } //Length: 45
		}

		[Nullable(2)]
		private override IBinaryTree System.Collections.Immutable.IBinaryTree.Right
		{
			private get { } //Length: 45
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
		private override IBinaryTree<T> System.Collections.Immutable.IBinaryTree<T>.Left
		{
			private get { } //Length: 45
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
		private override IBinaryTree<T> System.Collections.Immutable.IBinaryTree<T>.Right
		{
			private get { } //Length: 45
		}

		public override T Value
		{
			 get { } //Length: 172
		}

		private static Node() { }

		private Node() { }

		private Node(T key, Node<T> left, Node<T> right, bool frozen = false) { }

		internal Node<T> Add(T key, IComparer<T> comparer, out bool mutated) { }

		private static int Balance(Node<T> tree) { }

		internal bool Contains(T key, IComparer<T> comparer) { }

		internal void CopyTo(T[] array, int arrayIndex) { }

		internal void CopyTo(Array array, int arrayIndex) { }

		private static Node<T> DoubleLeft(Node<T> tree) { }

		private static Node<T> DoubleRight(Node<T> tree) { }

		internal void Freeze() { }

		public override int get_Count() { }

		public override int get_Height() { }

		public override bool get_IsEmpty() { }

		internal T get_Item(int index) { }

		internal T get_Key() { }

		public Node<T> get_Left() { }

		[NullableContext(2)]
		internal T get_Max() { }

		[NullableContext(2)]
		internal T get_Min() { }

		public Node<T> get_Right() { }

		public override T get_Value() { }

		[NullableContext(0)]
		internal Enumerator<T> GetEnumerator(Builder<T> builder) { }

		[NullableContext(0)]
		public Enumerator<T> GetEnumerator() { }

		internal int IndexOf(T key, IComparer<T> comparer) { }

		private static bool IsLeftHeavy(Node<T> tree) { }

		private static bool IsRightHeavy(Node<T> tree) { }

		internal T ItemRef(int index) { }

		private static Node<T> MakeBalanced(Node<T> tree) { }

		private Node<T> Mutate(Node<T> left = null, Node<T> right = null) { }

		internal static Node<T> NodeTreeFromList(IOrderedCollection<T> items, int start, int length) { }

		internal Node<T> Remove(T key, IComparer<T> comparer, out bool mutated) { }

		internal IEnumerator<T> Reverse() { }

		private static Node<T> RotateLeft(Node<T> tree) { }

		private static Node<T> RotateRight(Node<T> tree) { }

		internal Node<T> Search(T key, IComparer<T> comparer) { }

		[ExcludeFromCodeCoverage]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[ExcludeFromCodeCoverage]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private override IBinaryTree System.Collections.Immutable.IBinaryTree.get_Left() { }

		private override IBinaryTree System.Collections.Immutable.IBinaryTree.get_Right() { }

		private override IBinaryTree<T> System.Collections.Immutable.IBinaryTree<T>.get_Left() { }

		private override IBinaryTree<T> System.Collections.Immutable.IBinaryTree<T>.get_Right() { }

	}

	private class ReverseEnumerable : IEnumerable<T>, IEnumerable
	{
		private readonly Node<T> _root; //Field offset: 0x0

		internal ReverseEnumerable(Node<T> root) { }

		public override IEnumerator<T> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private const float RefillOverIncrementalThreshold = 0,15; //Field offset: 0x0
	public static readonly ImmutableSortedSet<T> Empty; //Field offset: 0x0
	private readonly Node<T> _root; //Field offset: 0x0
	private readonly IComparer<T> _comparer; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 49
	}

	public bool IsEmpty
	{
		 get { } //Length: 46
	}

	public override T Item
	{
		 get { } //Length: 169
	}

	public override IComparer<T> KeyComparer
	{
		 get { } //Length: 5
	}

	[Nullable(2)]
	public T Max
	{
		[NullableContext(2)]
		 get { } //Length: 166
	}

	[Nullable(2)]
	public T Min
	{
		[NullableContext(2)]
		 get { } //Length: 166
	}

	internal IBinaryTree Root
	{
		internal get { } //Length: 5
	}

	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		private get { } //Length: 3
	}

	private override T System.Collections.Generic.IList<T>.Item
	{
		private get { } //Length: 192
		private set { } //Length: 57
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

	private override bool System.Collections.IList.IsFixedSize
	{
		private get { } //Length: 3
	}

	private override bool System.Collections.IList.IsReadOnly
	{
		private get { } //Length: 3
	}

	[Nullable(2)]
	private override object System.Collections.IList.Item
	{
		private get { } //Length: 204
		private set { } //Length: 57
	}

	private static ImmutableSortedSet`1() { }

	internal ImmutableSortedSet`1(IComparer<T> comparer = null) { }

	private ImmutableSortedSet`1(Node<T> root, IComparer<T> comparer) { }

	public ImmutableSortedSet<T> Add(T value) { }

	public ImmutableSortedSet<T> Clear() { }

	public override bool Contains(T value) { }

	public ImmutableSortedSet<T> Except(IEnumerable<T> other) { }

	public override int get_Count() { }

	public bool get_IsEmpty() { }

	public override T get_Item(int index) { }

	public override IComparer<T> get_KeyComparer() { }

	[NullableContext(2)]
	public T get_Max() { }

	[NullableContext(2)]
	public T get_Min() { }

	internal IBinaryTree get_Root() { }

	[NullableContext(0)]
	public override Enumerator<T> GetEnumerator() { }

	public override int IndexOf(T item) { }

	public ImmutableSortedSet<T> Intersect(IEnumerable<T> other) { }

	public override bool IsProperSubsetOf(IEnumerable<T> other) { }

	public override bool IsProperSupersetOf(IEnumerable<T> other) { }

	public override bool IsSubsetOf(IEnumerable<T> other) { }

	public override bool IsSupersetOf(IEnumerable<T> other) { }

	public T ItemRef(int index) { }

	private ImmutableSortedSet<T> LeafToRootRefill(IEnumerable<T> addedItems) { }

	public override bool Overlaps(IEnumerable<T> other) { }

	public ImmutableSortedSet<T> Remove(T value) { }

	public IEnumerable<T> Reverse() { }

	public override bool SetEquals(IEnumerable<T> other) { }

	public ImmutableSortedSet<T> SymmetricExcept(IEnumerable<T> other) { }

	private override void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private override void System.Collections.Generic.ICollection<T>.Clear() { }

	private override void System.Collections.Generic.ICollection<T>.CopyTo(T[] array, int arrayIndex) { }

	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<T>.Remove(T item) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override T System.Collections.Generic.IList<T>.get_Item(int index) { }

	private override void System.Collections.Generic.IList<T>.Insert(int index, T item) { }

	private override void System.Collections.Generic.IList<T>.RemoveAt(int index) { }

	private override void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }

	private override bool System.Collections.Generic.ISet<T>.Add(T item) { }

	private override void System.Collections.Generic.ISet<T>.ExceptWith(IEnumerable<T> other) { }

	private override void System.Collections.Generic.ISet<T>.IntersectWith(IEnumerable<T> other) { }

	private override void System.Collections.Generic.ISet<T>.SymmetricExceptWith(IEnumerable<T> other) { }

	private override void System.Collections.Generic.ISet<T>.UnionWith(IEnumerable<T> other) { }

	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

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

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.Add(T value) { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.Clear() { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.Except(IEnumerable<T> other) { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.Intersect(IEnumerable<T> other) { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.Remove(T value) { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.SymmetricExcept(IEnumerable<T> other) { }

	private override IImmutableSet<T> System.Collections.Immutable.IImmutableSet<T>.Union(IEnumerable<T> other) { }

	public Builder<T> ToBuilder() { }

	private static bool TryCastToImmutableSortedSet(IEnumerable<T> sequence, out ImmutableSortedSet<T>& other) { }

	public override bool TryGetValue(T equalValue, out T actualValue) { }

	public ImmutableSortedSet<T> Union(IEnumerable<T> other) { }

	private ImmutableSortedSet<T> UnionIncremental(IEnumerable<T> items) { }

	public ImmutableSortedSet<T> WithComparer(IComparer<T> comparer) { }

	private static ImmutableSortedSet<T> Wrap(Node<T> root, IComparer<T> comparer) { }

	private ImmutableSortedSet<T> Wrap(Node<T> root) { }

}

