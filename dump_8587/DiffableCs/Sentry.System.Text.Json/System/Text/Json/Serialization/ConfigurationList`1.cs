namespace System.Text.Json.Serialization;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[DebuggerTypeProxy(typeof(ConfigurationListDebugView))]
[DefaultMember("Item")]
internal abstract class ConfigurationList : IList<TItem>, ICollection<TItem>, IEnumerable<TItem>, IEnumerable
{
	private sealed class ConfigurationListDebugView
	{
		[CompilerGenerated]
		private ConfigurationList<TItem> <collection>P; //Field offset: 0x0

		[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
		public TItem[] Items
		{
			 get { } //Length: 55
		}

		public ConfigurationListDebugView(ConfigurationList<TItem> collection) { }

		public TItem[] get_Items() { }

	}

	protected readonly List<TItem> _list; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 26
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string DebuggerDisplay
	{
		private get { } //Length: 163
	}

	public abstract bool IsReadOnly
	{
		 get { } //Length: 0
	}

	public override TItem Item
	{
		 get { } //Length: 65
		 set { } //Length: 155
	}

	public ConfigurationList`1(IEnumerable<TItem> source = null) { }

	public override void Add(TItem item) { }

	public override void Clear() { }

	public override bool Contains(TItem item) { }

	public override void CopyTo(TItem[] array, int arrayIndex) { }

	public override int get_Count() { }

	private string get_DebuggerDisplay() { }

	public abstract bool get_IsReadOnly() { }

	public override TItem get_Item(int index) { }

	public Enumerator<TItem> GetEnumerator() { }

	public override int IndexOf(TItem item) { }

	public override void Insert(int index, TItem item) { }

	protected abstract void OnCollectionModifying() { }

	public override bool Remove(TItem item) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, TItem value) { }

	private override IEnumerator<TItem> System.Collections.Generic.IEnumerable<TItem>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	protected override void ValidateAddedValue(TItem item) { }

}

