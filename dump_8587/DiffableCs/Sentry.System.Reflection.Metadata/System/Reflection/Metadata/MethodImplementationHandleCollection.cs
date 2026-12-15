namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodImplementationHandleCollection : IReadOnlyCollection<MethodImplementationHandle>, IEnumerable<MethodImplementationHandle>, IEnumerable
{
	internal struct Enumerator : IEnumerator<MethodImplementationHandle>, IEnumerator, IDisposable
	{
		private const int EnumEnded = 16777216; //Field offset: 0x0
		private readonly int _lastRowId; //Field offset: 0x0
		private int _currentRowId; //Field offset: 0x4

		public override MethodImplementationHandle Current
		{
			 get { } //Length: 9
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 72
		}

		internal Enumerator(int firstRowId, int lastRowId) { }

		public override MethodImplementationHandle get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

		private override void System.IDisposable.Dispose() { }

	}

	private readonly int _firstRowId; //Field offset: 0x0
	private readonly int _lastRowId; //Field offset: 0x4

	public override int Count
	{
		 get { } //Length: 8
	}

	[NullableContext(1)]
	internal MethodImplementationHandleCollection(MetadataReader reader, TypeDefinitionHandle containingType) { }

	public override int get_Count() { }

	public Enumerator GetEnumerator() { }

	private override IEnumerator<MethodImplementationHandle> System.Collections.Generic.IEnumerable<System.Reflection.Metadata.MethodImplementationHandle>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

