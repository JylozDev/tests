namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct TypeDefinitionHandleCollection : IReadOnlyCollection<TypeDefinitionHandle>, IEnumerable<TypeDefinitionHandle>, IEnumerable
{
	internal struct Enumerator : IEnumerator<TypeDefinitionHandle>, IEnumerator, IDisposable
	{
		private const int EnumEnded = 16777216; //Field offset: 0x0
		private readonly int _lastRowId; //Field offset: 0x0
		private int _currentRowId; //Field offset: 0x4

		public override TypeDefinitionHandle Current
		{
			 get { } //Length: 9
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 72
		}

		internal Enumerator(int lastRowId) { }

		public override TypeDefinitionHandle get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

		private override void System.IDisposable.Dispose() { }

	}

	private readonly int _lastRowId; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 3
	}

	internal TypeDefinitionHandleCollection(int lastRowId) { }

	public override int get_Count() { }

	public Enumerator GetEnumerator() { }

	private override IEnumerator<TypeDefinitionHandle> System.Collections.Generic.IEnumerable<System.Reflection.Metadata.TypeDefinitionHandle>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

