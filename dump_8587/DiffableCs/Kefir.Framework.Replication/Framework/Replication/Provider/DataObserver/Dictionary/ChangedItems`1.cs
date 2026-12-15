namespace Framework.Replication.Provider.DataObserver.Dictionary;

[IsReadOnly]
public struct ChangedItems : IEnumerable<KeyValuePair`2<T, IDataObserverNode>>, IEnumerable
{
	internal struct Enumerator : IEnumerator<KeyValuePair`2<T, IDataObserverNode>>, IEnumerator, IDisposable
	{
		[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
		private ObservedNode<T> _node; //Field offset: 0x0
		private int _remaining; //Field offset: 0x0
		[CompilerGenerated]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private KeyValuePair<T, IDataObserverNode> <Current>k__BackingField; //Field offset: 0x0

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public private override KeyValuePair<T, IDataObserverNode> Current
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 210
			[CompilerGenerated]
			private set { } //Length: 202
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			[NullableContext(1)]
			private get { } //Length: 253
		}

		public Enumerator(ObservedNode<T> node, int count) { }

		public override void Dispose() { }

		[CompilerGenerated]
		[IsReadOnly]
		public override KeyValuePair<T, IDataObserverNode> get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		[CompilerGenerated]
		private void set_Current(KeyValuePair<T, IDataObserverNode> value) { }

		[NullableContext(1)]
		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly ObservedNode<T> _first; //Field offset: 0x0
	public readonly int Count; //Field offset: 0x0

	public ChangedItems`1(ObservedNode<T> last, int sinceTick) { }

	public Enumerator<T> GetEnumerator() { }

	private override IEnumerator<KeyValuePair`2<T, IDataObserverNode>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<T,Framework.Replication.DataObserver.IDataObserverNode>>.GetEnumerator() { }

	[NullableContext(1)]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

