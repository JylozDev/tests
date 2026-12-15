namespace System.Reflection.Metadata;

[DefaultMember("Item")]
[IsReadOnly]
internal struct GenericParameterHandleCollection : IReadOnlyList<GenericParameterHandle>, IEnumerable<GenericParameterHandle>, IEnumerable, IReadOnlyCollection<GenericParameterHandle>
{
	internal struct Enumerator : IEnumerator<GenericParameterHandle>, IEnumerator, IDisposable
	{
		private const int EnumEnded = 16777216; //Field offset: 0x0
		private readonly int _lastRowId; //Field offset: 0x0
		private int _currentRowId; //Field offset: 0x4

		public override GenericParameterHandle Current
		{
			 get { } //Length: 9
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 72
		}

		internal Enumerator(int firstRowId, int lastRowId) { }

		public override GenericParameterHandle get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

		private override void System.IDisposable.Dispose() { }

	}

	private readonly int _firstRowId; //Field offset: 0x0
	private readonly ushort _count; //Field offset: 0x4

	public override int Count
	{
		 get { } //Length: 5
	}

	public override GenericParameterHandle Item
	{
		 get { } //Length: 49
	}

	internal GenericParameterHandleCollection(int firstRowId, ushort count) { }

	public override int get_Count() { }

	public override GenericParameterHandle get_Item(int index) { }

	public Enumerator GetEnumerator() { }

	private override IEnumerator<GenericParameterHandle> System.Collections.Generic.IEnumerable<System.Reflection.Metadata.GenericParameterHandle>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

