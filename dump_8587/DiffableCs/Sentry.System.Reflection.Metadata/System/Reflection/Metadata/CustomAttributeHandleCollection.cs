namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct CustomAttributeHandleCollection : IReadOnlyCollection<CustomAttributeHandle>, IEnumerable<CustomAttributeHandle>, IEnumerable
{
	internal struct Enumerator : IEnumerator<CustomAttributeHandle>, IEnumerator, IDisposable
	{
		private const int EnumEnded = 16777216; //Field offset: 0x0
		private readonly MetadataReader _reader; //Field offset: 0x0
		private readonly int _lastRowId; //Field offset: 0x8
		private int _currentRowId; //Field offset: 0xC

		public override CustomAttributeHandle Current
		{
			 get { } //Length: 78
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 130
		}

		[NullableContext(1)]
		internal Enumerator(MetadataReader reader, int firstRowId, int lastRowId) { }

		public override CustomAttributeHandle get_Current() { }

		private CustomAttributeHandle GetCurrentCustomAttributeIndirect() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

		private override void System.IDisposable.Dispose() { }

	}

	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _firstRowId; //Field offset: 0x8
	private readonly int _lastRowId; //Field offset: 0xC

	public override int Count
	{
		 get { } //Length: 9
	}

	[NullableContext(1)]
	internal CustomAttributeHandleCollection(MetadataReader reader) { }

	[NullableContext(1)]
	internal CustomAttributeHandleCollection(MetadataReader reader, EntityHandle handle) { }

	public override int get_Count() { }

	public Enumerator GetEnumerator() { }

	private override IEnumerator<CustomAttributeHandle> System.Collections.Generic.IEnumerable<System.Reflection.Metadata.CustomAttributeHandle>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

