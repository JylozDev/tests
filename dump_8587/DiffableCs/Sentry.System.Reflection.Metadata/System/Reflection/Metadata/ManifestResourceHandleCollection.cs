namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ManifestResourceHandleCollection : IReadOnlyCollection<ManifestResourceHandle>, IEnumerable<ManifestResourceHandle>, IEnumerable
{
	internal struct Enumerator : IEnumerator<ManifestResourceHandle>, IEnumerator, IDisposable
	{
		private const int EnumEnded = 16777216; //Field offset: 0x0
		private readonly int _lastRowId; //Field offset: 0x0
		private int _currentRowId; //Field offset: 0x4

		public override ManifestResourceHandle Current
		{
			 get { } //Length: 9
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 72
		}

		internal Enumerator(int lastRowId) { }

		public override ManifestResourceHandle get_Current() { }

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

	internal ManifestResourceHandleCollection(int lastRowId) { }

	public override int get_Count() { }

	public Enumerator GetEnumerator() { }

	private override IEnumerator<ManifestResourceHandle> System.Collections.Generic.IEnumerable<System.Reflection.Metadata.ManifestResourceHandle>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

