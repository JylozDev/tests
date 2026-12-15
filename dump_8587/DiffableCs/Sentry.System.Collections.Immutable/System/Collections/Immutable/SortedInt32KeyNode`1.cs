namespace System.Collections.Immutable;

[DebuggerDisplay("{_key} = {_value}")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class SortedInt32KeyNode : IBinaryTree
{
	[CompilerGenerated]
	private sealed class <get_Values>d__26 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TValue <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public SortedInt32KeyNode<TValue> <>4__this; //Field offset: 0x0
		private Enumerator<TValue> <>7__wrap1; //Field offset: 0x0

		private override TValue System.Collections.Generic.IEnumerator<TValue>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 21
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 54
		}

		[DebuggerHidden]
		public <get_Values>d__26(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

		[DebuggerHidden]
		private override TValue System.Collections.Generic.IEnumerator<TValue>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[NullableContext(0)]
	internal struct Enumerator : IEnumerator<KeyValuePair`2<Int32, TValue>>, IEnumerator, IDisposable, ISecurePooledObjectUser
	{
		private static readonly SecureObjectPool<Stack`1<RefAsValueType`1<SortedInt32KeyNode`1<TValue>>>, Enumerator<TValue>> s_enumeratingStacks; //Field offset: 0x0
		private readonly int _poolUserId; //Field offset: 0x0
		private SortedInt32KeyNode<TValue> _root; //Field offset: 0x0
		private SecurePooledObject<Stack`1<RefAsValueType`1<SortedInt32KeyNode`1<TValue>>>> _stack; //Field offset: 0x0
		private SortedInt32KeyNode<TValue> _current; //Field offset: 0x0

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public override KeyValuePair<Int32, TValue> Current
		{
			 get { } //Length: 277
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 203
		}

		private override int System.Collections.Immutable.ISecurePooledObjectUser.PoolUserId
		{
			private get { } //Length: 3
		}

		private static Enumerator() { }

		[NullableContext(1)]
		internal Enumerator(SortedInt32KeyNode<TValue> root) { }

		public override void Dispose() { }

		public override KeyValuePair<Int32, TValue> get_Current() { }

		public override bool MoveNext() { }

		private void PushLeft(SortedInt32KeyNode<TValue> node) { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override int System.Collections.Immutable.ISecurePooledObjectUser.get_PoolUserId() { }

		internal void ThrowIfDisposed() { }

	}

	internal static readonly SortedInt32KeyNode<TValue> EmptyNode; //Field offset: 0x0
	private readonly int _key; //Field offset: 0x0
	private readonly TValue _value; //Field offset: 0x0
	private bool _frozen; //Field offset: 0x0
	private byte _height; //Field offset: 0x0
	private SortedInt32KeyNode<TValue> _left; //Field offset: 0x0
	private SortedInt32KeyNode<TValue> _right; //Field offset: 0x0

	public override int Height
	{
		 get { } //Length: 5
	}

	public override bool IsEmpty
	{
		 get { } //Length: 9
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public SortedInt32KeyNode<TValue> Left
	{
		 get { } //Length: 5
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public SortedInt32KeyNode<TValue> Right
	{
		 get { } //Length: 5
	}

	private override int System.Collections.Immutable.IBinaryTree.Count
	{
		private get { } //Length: 57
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

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public KeyValuePair<Int32, TValue> Value
	{
		 get { } //Length: 80
	}

	internal IEnumerable<TValue> Values
	{
		[IteratorStateMachine(typeof(<get_Values>d__26))]
		internal get { } //Length: 212
	}

	private static SortedInt32KeyNode`1() { }

	private SortedInt32KeyNode`1() { }

	private SortedInt32KeyNode`1(int key, TValue value, SortedInt32KeyNode<TValue> left, SortedInt32KeyNode<TValue> right, bool frozen = false) { }

	private static int Balance(SortedInt32KeyNode<TValue> tree) { }

	private static SortedInt32KeyNode<TValue> DoubleLeft(SortedInt32KeyNode<TValue> tree) { }

	private static SortedInt32KeyNode<TValue> DoubleRight(SortedInt32KeyNode<TValue> tree) { }

	internal void Freeze(Action<KeyValuePair`2<Int32, TValue>> freezeAction = null) { }

	public override int get_Height() { }

	public override bool get_IsEmpty() { }

	public SortedInt32KeyNode<TValue> get_Left() { }

	public SortedInt32KeyNode<TValue> get_Right() { }

	public KeyValuePair<Int32, TValue> get_Value() { }

	[IteratorStateMachine(typeof(<get_Values>d__26))]
	internal IEnumerable<TValue> get_Values() { }

	[NullableContext(0)]
	public Enumerator<TValue> GetEnumerator() { }

	[NullableContext(2)]
	internal TValue GetValueOrDefault(int key) { }

	private static bool IsLeftHeavy(SortedInt32KeyNode<TValue> tree) { }

	private static bool IsRightHeavy(SortedInt32KeyNode<TValue> tree) { }

	private static SortedInt32KeyNode<TValue> MakeBalanced(SortedInt32KeyNode<TValue> tree) { }

	private SortedInt32KeyNode<TValue> Mutate(SortedInt32KeyNode<TValue> left = null, SortedInt32KeyNode<TValue> right = null) { }

	internal SortedInt32KeyNode<TValue> Remove(int key, out bool mutated) { }

	private SortedInt32KeyNode<TValue> RemoveRecursive(int key, out bool mutated) { }

	private static SortedInt32KeyNode<TValue> RotateLeft(SortedInt32KeyNode<TValue> tree) { }

	private static SortedInt32KeyNode<TValue> RotateRight(SortedInt32KeyNode<TValue> tree) { }

	internal SortedInt32KeyNode<TValue> SetItem(int key, TValue value, IEqualityComparer<TValue> valueComparer, out bool replacedExistingValue, out bool mutated) { }

	private SortedInt32KeyNode<TValue> SetOrAdd(int key, TValue value, IEqualityComparer<TValue> valueComparer, bool overwriteExistingValue, out bool replacedExistingValue, out bool mutated) { }

	private override int System.Collections.Immutable.IBinaryTree.get_Count() { }

	private override IBinaryTree System.Collections.Immutable.IBinaryTree.get_Left() { }

	private override IBinaryTree System.Collections.Immutable.IBinaryTree.get_Right() { }

	internal bool TryGetValue(int key, out TValue value) { }

}

