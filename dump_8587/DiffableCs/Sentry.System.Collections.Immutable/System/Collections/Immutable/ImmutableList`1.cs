namespace System.Collections.Immutable;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy`1))]
[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class ImmutableList : IImmutableList<T>, IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IList<T>, ICollection<T>, IList, ICollection, IOrderedCollection<T>, IImmutableListQueries<T>, IStrongEnumerable<T, Enumerator<T>>
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableListBuilderDebuggerProxy`1))]
	[DefaultMember("Item")]
	[Nullable(0)]
	internal sealed class Builder : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IOrderedCollection<T>, IImmutableListQueries<T>, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		private Node<T> _root; //Field offset: 0x0
		private ImmutableList<T> _immutable; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private object _syncRoot; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 26
		}

		public override T Item
		{
			 get { } //Length: 64
			 set { } //Length: 112
		}

		[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
		internal Node<T> Root
		{
			internal get { } //Length: 5
			private set { } //Length: 733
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
			private get { } //Length: 97
			private set { } //Length: 220
		}

		private override T System.Collections.Immutable.IOrderedCollection<T>.Item
		{
			private get { } //Length: 79
		}

		internal int Version
		{
			internal get { } //Length: 4
		}

		internal Builder(ImmutableList<T> list) { }

		public override void Add(T item) { }

		public void AddRange(IEnumerable<T> items) { }

		public override int BinarySearch(int index, int count, T item, IComparer<T> comparer) { }

		public override int BinarySearch(T item, IComparer<T> comparer) { }

		public override int BinarySearch(T item) { }

		public override void Clear() { }

		public override bool Contains(T item) { }

		public override ImmutableList<TOutput> ConvertAll(Func<T, TOutput> converter) { }

		public override void CopyTo(int index, T[] array, int arrayIndex, int count) { }

		public override void CopyTo(T[] array) { }

		public override void CopyTo(T[] array, int arrayIndex) { }

		public override bool Exists(Predicate<T> match) { }

		public override T Find(Predicate<T> match) { }

		public override ImmutableList<T> FindAll(Predicate<T> match) { }

		public override int FindIndex(int startIndex, Predicate<T> match) { }

		public override int FindIndex(int startIndex, int count, Predicate<T> match) { }

		public override int FindIndex(Predicate<T> match) { }

		public override T FindLast(Predicate<T> match) { }

		public override int FindLastIndex(Predicate<T> match) { }

		public override int FindLastIndex(int startIndex, int count, Predicate<T> match) { }

		public override int FindLastIndex(int startIndex, Predicate<T> match) { }

		public override void ForEach(Action<T> action) { }

		public override int get_Count() { }

		public override T get_Item(int index) { }

		internal Node<T> get_Root() { }

		internal int get_Version() { }

		public Enumerator<T> GetEnumerator() { }

		public override ImmutableList<T> GetRange(int index, int count) { }

		public int IndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer) { }

		public override int IndexOf(T item) { }

		public int IndexOf(T item, int index, int count) { }

		public int IndexOf(T item, int index) { }

		public override void Insert(int index, T item) { }

		public void InsertRange(int index, IEnumerable<T> items) { }

		public T ItemRef(int index) { }

		public int LastIndexOf(T item) { }

		public int LastIndexOf(T item, int startIndex) { }

		public int LastIndexOf(T item, int startIndex, int count) { }

		public int LastIndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer) { }

		public override bool Remove(T item) { }

		public int RemoveAll(Predicate<T> match) { }

		public override void RemoveAt(int index) { }

		public void Reverse(int index, int count) { }

		public void Reverse() { }

		public override void set_Item(int index, T value) { }

		private void set_Root(Node<T> value) { }

		public void Sort() { }

		public void Sort(Comparison<T> comparison) { }

		public void Sort(IComparer<T> comparer) { }

		public void Sort(int index, int count, IComparer<T> comparer) { }

		private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private override void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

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

		private override void System.Collections.IList.set_Item(int index, object value) { }

		private override T System.Collections.Immutable.IOrderedCollection<T>.get_Item(int index) { }

		public ImmutableList<T> ToImmutable() { }

		public override bool TrueForAll(Predicate<T> match) { }

	}

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[NullableContext(0)]
	internal struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable, ISecurePooledObjectUser, IStrongEnumerator<T>
	{
		private static readonly SecureObjectPool<Stack`1<RefAsValueType`1<Node<T>>>, Enumerator<T>> s_EnumeratingStacks; //Field offset: 0x0
		private readonly Builder<T> _builder; //Field offset: 0x0
		private readonly int _poolUserId; //Field offset: 0x0
		private readonly int _startIndex; //Field offset: 0x0
		private readonly int _count; //Field offset: 0x0
		private int _remainingCount; //Field offset: 0x0
		private readonly bool _reversed; //Field offset: 0x0
		private Node<T> _root; //Field offset: 0x0
		private SecurePooledObject<Stack`1<RefAsValueType`1<Node<T>>>> _stack; //Field offset: 0x0
		private Node<T> _current; //Field offset: 0x0
		private int _enumeratingBuilderVersion; //Field offset: 0x0

		[Nullable(1)]
		public override T Current
		{
			[NullableContext(1)]
			 get { } //Length: 243
		}

		[Nullable(2)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 194
		}

		private override int System.Collections.Immutable.ISecurePooledObjectUser.PoolUserId
		{
			private get { } //Length: 4
		}

		private static Enumerator() { }

		internal Enumerator(Node<T> root, Builder<T> builder = null, int startIndex = -1, int count = -1, bool reversed = false) { }

		public override void Dispose() { }

		[NullableContext(1)]
		public override T get_Current() { }

		public override bool MoveNext() { }

		private Node<T> NextBranch(Node<T> node) { }

		private Node<T> PreviousBranch(Node<T> node) { }

		private void PushNext(Node<T> node) { }

		public override void Reset() { }

		private void ResetStack() { }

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
		private T _key; //Field offset: 0x0
		private bool _frozen; //Field offset: 0x0
		private byte _height; //Field offset: 0x0
		private int _count; //Field offset: 0x0
		private Node<T> _left; //Field offset: 0x0
		private Node<T> _right; //Field offset: 0x0

		private int BalanceFactor
		{
			private get { } //Length: 42
		}

		public override int Count
		{
			 get { } //Length: 4
		}

		public override int Height
		{
			 get { } //Length: 5
		}

		private bool IsBalanced
		{
			private get { } //Length: 50
		}

		public override bool IsEmpty
		{
			 get { } //Length: 9
		}

		private bool IsLeftHeavy
		{
			private get { } //Length: 48
		}

		private bool IsRightHeavy
		{
			private get { } //Length: 48
		}

		internal T Item
		{
			internal get { } //Length: 208
		}

		internal T Key
		{
			internal get { } //Length: 11
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 0})]
		public Node<T> Left
		{
			 get { } //Length: 5
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 0})]
		public Node<T> Right
		{
			 get { } //Length: 5
		}

		[Nullable(2)]
		private override IBinaryTree System.Collections.Immutable.IBinaryTree.Left
		{
			private get { } //Length: 5
		}

		[Nullable(2)]
		private override IBinaryTree System.Collections.Immutable.IBinaryTree.Right
		{
			private get { } //Length: 5
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
		private override IBinaryTree<T> System.Collections.Immutable.IBinaryTree<T>.Left
		{
			private get { } //Length: 5
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
		private override IBinaryTree<T> System.Collections.Immutable.IBinaryTree<T>.Right
		{
			private get { } //Length: 5
		}

		public override T Value
		{
			 get { } //Length: 11
		}

		private static Node() { }

		private Node() { }

		private Node(T key, Node<T> left, Node<T> right, bool frozen = false) { }

		internal Node<T> Add(T key) { }

		internal Node<T> AddRange(IEnumerable<T> keys) { }

		private Node<T> Balance() { }

		private Node<T> BalanceLeft() { }

		private Node<T> BalanceMany() { }

		private Node<T> BalanceRight() { }

		internal int BinarySearch(int index, int count, T item, IComparer<T> comparer) { }

		private static bool Contains(Node<T> node, T value, IEqualityComparer<T> equalityComparer) { }

		internal bool Contains(T item, IEqualityComparer<T> equalityComparer) { }

		internal Node<TOutput> ConvertAll(Func<T, TOutput> converter) { }

		internal void CopyTo(T[] array, int arrayIndex) { }

		internal void CopyTo(Array array, int arrayIndex) { }

		internal void CopyTo(int index, T[] array, int arrayIndex, int count) { }

		internal void CopyTo(T[] array) { }

		private static Node<T> CreateLeaf(T key) { }

		private static Node<T> CreateRange(IEnumerable<T> keys) { }

		private Node<T> DoubleLeft() { }

		private Node<T> DoubleRight() { }

		internal bool Exists(Predicate<T> match) { }

		internal T Find(Predicate<T> match) { }

		internal ImmutableList<T> FindAll(Predicate<T> match) { }

		internal int FindIndex(Predicate<T> match) { }

		internal int FindIndex(int startIndex, Predicate<T> match) { }

		internal int FindIndex(int startIndex, int count, Predicate<T> match) { }

		internal T FindLast(Predicate<T> match) { }

		internal int FindLastIndex(int startIndex, int count, Predicate<T> match) { }

		internal int FindLastIndex(int startIndex, Predicate<T> match) { }

		internal int FindLastIndex(Predicate<T> match) { }

		internal void Freeze() { }

		private int get_BalanceFactor() { }

		public override int get_Count() { }

		public override int get_Height() { }

		private bool get_IsBalanced() { }

		public override bool get_IsEmpty() { }

		private bool get_IsLeftHeavy() { }

		private bool get_IsRightHeavy() { }

		internal T get_Item(int index) { }

		internal T get_Key() { }

		public Node<T> get_Left() { }

		public Node<T> get_Right() { }

		public override T get_Value() { }

		[NullableContext(0)]
		public Enumerator<T> GetEnumerator() { }

		[NullableContext(0)]
		internal Enumerator<T> GetEnumerator(Builder<T> builder) { }

		internal int IndexOf(T item, IEqualityComparer<T> equalityComparer) { }

		internal int IndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer) { }

		internal Node<T> Insert(int index, T key) { }

		internal Node<T> InsertRange(int index, IEnumerable<T> keys) { }

		internal T ItemRef(int index) { }

		internal int LastIndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer) { }

		private Node<T> MutateBoth(Node<T> left, Node<T> right) { }

		private Node<T> MutateKey(T key) { }

		private Node<T> MutateLeft(Node<T> left) { }

		private Node<T> MutateRight(Node<T> right) { }

		internal static Node<T> NodeTreeFromList(IOrderedCollection<T> items, int start, int length) { }

		private static int ParentCount(Node<T> left, Node<T> right) { }

		private static byte ParentHeight(Node<T> left, Node<T> right) { }

		internal Node<T> RemoveAll(Predicate<T> match) { }

		internal Node<T> RemoveAt(int index) { }

		internal Node<T> ReplaceAt(int index, T value) { }

		internal Node<T> Reverse() { }

		internal Node<T> Reverse(int index, int count) { }

		private Node<T> RotateLeft() { }

		private Node<T> RotateRight() { }

		internal Node<T> Sort() { }

		internal Node<T> Sort(Comparison<T> comparison) { }

		internal Node<T> Sort(IComparer<T> comparer) { }

		internal Node<T> Sort(int index, int count, IComparer<T> comparer) { }

		[ExcludeFromCodeCoverage]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[ExcludeFromCodeCoverage]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private override IBinaryTree System.Collections.Immutable.IBinaryTree.get_Left() { }

		private override IBinaryTree System.Collections.Immutable.IBinaryTree.get_Right() { }

		private override IBinaryTree<T> System.Collections.Immutable.IBinaryTree<T>.get_Left() { }

		private override IBinaryTree<T> System.Collections.Immutable.IBinaryTree<T>.get_Right() { }

		internal bool TrueForAll(Predicate<T> match) { }

	}

	public static readonly ImmutableList<T> Empty; //Field offset: 0x0
	private readonly Node<T> _root; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 26
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public bool IsEmpty
	{
		 get { } //Length: 42
	}

	public override T Item
	{
		 get { } //Length: 67
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	internal Node<T> Root
	{
		internal get { } //Length: 5
	}

	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		private get { } //Length: 3
	}

	private override T System.Collections.Generic.IList<T>.Item
	{
		private get { } //Length: 85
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
		private get { } //Length: 103
		private set { } //Length: 57
	}

	private override T System.Collections.Immutable.IOrderedCollection<T>.Item
	{
		private get { } //Length: 85
	}

	private static ImmutableList`1() { }

	internal ImmutableList`1() { }

	private ImmutableList`1(Node<T> root) { }

	public ImmutableList<T> Add(T value) { }

	public ImmutableList<T> AddRange(IEnumerable<T> items) { }

	public override int BinarySearch(T item) { }

	public override int BinarySearch(T item, IComparer<T> comparer) { }

	public override int BinarySearch(int index, int count, T item, IComparer<T> comparer) { }

	public ImmutableList<T> Clear() { }

	public override bool Contains(T value) { }

	public override ImmutableList<TOutput> ConvertAll(Func<T, TOutput> converter) { }

	public override void CopyTo(int index, T[] array, int arrayIndex, int count) { }

	public override void CopyTo(T[] array) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	private static ImmutableList<T> CreateRange(IEnumerable<T> items) { }

	public override bool Exists(Predicate<T> match) { }

	public override T Find(Predicate<T> match) { }

	public override ImmutableList<T> FindAll(Predicate<T> match) { }

	public override int FindIndex(Predicate<T> match) { }

	public override int FindIndex(int startIndex, int count, Predicate<T> match) { }

	public override int FindIndex(int startIndex, Predicate<T> match) { }

	public override T FindLast(Predicate<T> match) { }

	public override int FindLastIndex(int startIndex, int count, Predicate<T> match) { }

	public override int FindLastIndex(int startIndex, Predicate<T> match) { }

	public override int FindLastIndex(Predicate<T> match) { }

	public override void ForEach(Action<T> action) { }

	public override int get_Count() { }

	public bool get_IsEmpty() { }

	public override T get_Item(int index) { }

	internal Node<T> get_Root() { }

	[NullableContext(0)]
	public override Enumerator<T> GetEnumerator() { }

	public override ImmutableList<T> GetRange(int index, int count) { }

	public override int IndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer) { }

	public override int IndexOf(T value) { }

	public ImmutableList<T> Insert(int index, T item) { }

	public ImmutableList<T> InsertRange(int index, IEnumerable<T> items) { }

	private static bool IsCompatibleObject(object value) { }

	public T ItemRef(int index) { }

	public override int LastIndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer) { }

	public ImmutableList<T> Remove(T value, IEqualityComparer<T> equalityComparer) { }

	public ImmutableList<T> Remove(T value) { }

	public ImmutableList<T> RemoveAll(Predicate<T> match) { }

	public ImmutableList<T> RemoveAt(int index) { }

	public ImmutableList<T> RemoveRange(IEnumerable<T> items) { }

	public ImmutableList<T> RemoveRange(IEnumerable<T> items, IEqualityComparer<T> equalityComparer) { }

	public ImmutableList<T> RemoveRange(int index, int count) { }

	public ImmutableList<T> Replace(T oldValue, T newValue, IEqualityComparer<T> equalityComparer) { }

	public ImmutableList<T> Replace(T oldValue, T newValue) { }

	public ImmutableList<T> Reverse(int index, int count) { }

	public ImmutableList<T> Reverse() { }

	public ImmutableList<T> SetItem(int index, T value) { }

	public ImmutableList<T> Sort() { }

	public ImmutableList<T> Sort(int index, int count, IComparer<T> comparer) { }

	public ImmutableList<T> Sort(IComparer<T> comparer) { }

	public ImmutableList<T> Sort(Comparison<T> comparison) { }

	private override void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private override void System.Collections.Generic.ICollection<T>.Clear() { }

	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<T>.Remove(T item) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override T System.Collections.Generic.IList<T>.get_Item(int index) { }

	private override void System.Collections.Generic.IList<T>.Insert(int index, T item) { }

	private override void System.Collections.Generic.IList<T>.RemoveAt(int index) { }

	private override void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }

	private override void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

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

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.Add(T value) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.AddRange(IEnumerable<T> items) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.Clear() { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.Insert(int index, T item) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.InsertRange(int index, IEnumerable<T> items) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.Remove(T value, IEqualityComparer<T> equalityComparer) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.RemoveAll(Predicate<T> match) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.RemoveAt(int index) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.RemoveRange(int index, int count) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.RemoveRange(IEnumerable<T> items, IEqualityComparer<T> equalityComparer) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.Replace(T oldValue, T newValue, IEqualityComparer<T> equalityComparer) { }

	private override IImmutableList<T> System.Collections.Immutable.IImmutableList<T>.SetItem(int index, T value) { }

	private override T System.Collections.Immutable.IOrderedCollection<T>.get_Item(int index) { }

	public Builder<T> ToBuilder() { }

	public override bool TrueForAll(Predicate<T> match) { }

	private static bool TryCastToImmutableList(IEnumerable<T> sequence, out ImmutableList<T>& other) { }

	private ImmutableList<T> Wrap(Node<T> root) { }

	private static ImmutableList<T> WrapNode(Node<T> root) { }

}

