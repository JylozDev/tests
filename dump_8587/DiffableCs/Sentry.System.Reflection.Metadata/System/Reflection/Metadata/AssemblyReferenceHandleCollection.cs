namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct AssemblyReferenceHandleCollection : IReadOnlyCollection<AssemblyReferenceHandle>, IEnumerable<AssemblyReferenceHandle>, IEnumerable
{
	internal struct Enumerator : IEnumerator<AssemblyReferenceHandle>, IEnumerator, IDisposable
	{
		private const int EnumEnded = 16777216; //Field offset: 0x0
		private readonly MetadataReader _reader; //Field offset: 0x0
		private int _currentRowId; //Field offset: 0x8
		private int _virtualRowId; //Field offset: 0xC

		public override AssemblyReferenceHandle Current
		{
			 get { } //Length: 35
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 100
		}

		[NullableContext(1)]
		internal Enumerator(MetadataReader reader) { }

		public override AssemblyReferenceHandle get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

		private override void System.IDisposable.Dispose() { }

	}

	private readonly MetadataReader _reader; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 34
	}

	[NullableContext(1)]
	internal AssemblyReferenceHandleCollection(MetadataReader reader) { }

	public override int get_Count() { }

	public Enumerator GetEnumerator() { }

	private override IEnumerator<AssemblyReferenceHandle> System.Collections.Generic.IEnumerable<System.Reflection.Metadata.AssemblyReferenceHandle>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

