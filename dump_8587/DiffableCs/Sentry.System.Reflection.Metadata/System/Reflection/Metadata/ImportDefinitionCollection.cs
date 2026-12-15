namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ImportDefinitionCollection : IEnumerable<ImportDefinition>, IEnumerable
{
	internal struct Enumerator : IEnumerator<ImportDefinition>, IEnumerator, IDisposable
	{
		private BlobReader _reader; //Field offset: 0x0
		private ImportDefinition _current; //Field offset: 0x20

		public override ImportDefinition Current
		{
			 get { } //Length: 17
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 76
		}

		internal Enumerator(MemoryBlock block) { }

		public override ImportDefinition get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.IDisposable.Dispose() { }

	}

	private readonly MemoryBlock _block; //Field offset: 0x0

	internal ImportDefinitionCollection(MemoryBlock block) { }

	public Enumerator GetEnumerator() { }

	private override IEnumerator<ImportDefinition> System.Collections.Generic.IEnumerable<System.Reflection.Metadata.ImportDefinition>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

