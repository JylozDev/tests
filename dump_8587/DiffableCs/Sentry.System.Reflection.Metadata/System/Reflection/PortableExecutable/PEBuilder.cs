namespace System.Reflection.PortableExecutable;

[Nullable(0)]
[NullableContext(1)]
internal abstract class PEBuilder
{
	[CompilerGenerated]
	private sealed class <GetContentToChecksum>d__32 : IEnumerable<Blob>, IEnumerable, IEnumerator<Blob>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Blob <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		private BlobBuilder peImage; //Field offset: 0x30
		public BlobBuilder <>3__peImage; //Field offset: 0x38
		private Blob checksumFixup; //Field offset: 0x40
		public Blob <>3__checksumFixup; //Field offset: 0x50
		private Blobs <>7__wrap1; //Field offset: 0x60
		private Blob <blob>5__3; //Field offset: 0x78

		private override Blob System.Collections.Generic.IEnumerator<System.Reflection.Metadata.Blob>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 69
		}

		[DebuggerHidden]
		public <GetContentToChecksum>d__32(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Blob> System.Collections.Generic.IEnumerable<System.Reflection.Metadata.Blob>.GetEnumerator() { }

		[DebuggerHidden]
		private override Blob System.Collections.Generic.IEnumerator<System.Reflection.Metadata.Blob>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetContentToSign>d__29 : IEnumerable<Blob>, IEnumerable, IEnumerator<Blob>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Blob <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		private int peHeadersSize; //Field offset: 0x2C
		public int <>3__peHeadersSize; //Field offset: 0x30
		private int peHeaderAlignment; //Field offset: 0x34
		public int <>3__peHeaderAlignment; //Field offset: 0x38
		private BlobBuilder peImage; //Field offset: 0x40
		public BlobBuilder <>3__peImage; //Field offset: 0x48
		private Blob strongNameSignatureFixup; //Field offset: 0x50
		public Blob <>3__strongNameSignatureFixup; //Field offset: 0x60
		private int <remainingHeaderToSign>5__2; //Field offset: 0x70
		private int <remainingHeader>5__3; //Field offset: 0x74
		private Blobs <>7__wrap3; //Field offset: 0x78
		private Blob <blob>5__5; //Field offset: 0x90
		private int <blobStart>5__6; //Field offset: 0xA0
		private int <blobLength>5__7; //Field offset: 0xA4
		private int <length>5__8; //Field offset: 0xA8

		private override Blob System.Collections.Generic.IEnumerator<System.Reflection.Metadata.Blob>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 69
		}

		[DebuggerHidden]
		public <GetContentToSign>d__29(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Blob> System.Collections.Generic.IEnumerable<System.Reflection.Metadata.Blob>.GetEnumerator() { }

		[DebuggerHidden]
		private override Blob System.Collections.Generic.IEnumerator<System.Reflection.Metadata.Blob>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[IsReadOnly]
	[Nullable(0)]
	internal struct Section
	{
		public readonly string Name; //Field offset: 0x0
		public readonly SectionCharacteristics Characteristics; //Field offset: 0x8

		public Section(string name, SectionCharacteristics characteristics) { }

	}

	[IsReadOnly]
	private struct SerializedSection
	{
		public readonly BlobBuilder Builder; //Field offset: 0x0
		public readonly string Name; //Field offset: 0x8
		public readonly SectionCharacteristics Characteristics; //Field offset: 0x10
		public readonly int RelativeVirtualAddress; //Field offset: 0x14
		public readonly int SizeOfRawData; //Field offset: 0x18
		public readonly int PointerToRawData; //Field offset: 0x1C

		public int VirtualSize
		{
			 get { } //Length: 32
		}

		public SerializedSection(BlobBuilder builder, string name, SectionCharacteristics characteristics, int relativeVirtualAddress, int sizeOfRawData, int pointerToRawData) { }

		public int get_VirtualSize() { }

	}

	private static readonly Byte[] s_dosHeader; //Field offset: 0x0
	internal static int DosHeaderSize; //Field offset: 0x8
	[CompilerGenerated]
	private readonly PEHeaderBuilder <Header>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<IEnumerable`1<Blob>, BlobContentId> <IdProvider>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsDeterministic>k__BackingField; //Field offset: 0x20
	private readonly Lazy<ImmutableArray`1<Section>> _lazySections; //Field offset: 0x28
	private Blob _lazyChecksum; //Field offset: 0x30

	public PEHeaderBuilder Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<IEnumerable`1<Blob>, BlobContentId> IdProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsDeterministic
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static PEBuilder() { }

	protected PEBuilder(PEHeaderBuilder header, Func<IEnumerable`1<Blob>, BlobContentId> deterministicIdProvider) { }

	private static uint AggregateChecksum(uint checksum, ushort value) { }

	private static uint CalculateChecksum(IEnumerable<Blob> blobs) { }

	internal static uint CalculateChecksum(BlobBuilder peImage, Blob checksumFixup) { }

	[NullableContext(0)]
	protected abstract ImmutableArray<Section> CreateSections() { }

	[CompilerGenerated]
	public PEHeaderBuilder get_Header() { }

	[CompilerGenerated]
	public Func<IEnumerable`1<Blob>, BlobContentId> get_IdProvider() { }

	[CompilerGenerated]
	public bool get_IsDeterministic() { }

	[IteratorStateMachine(typeof(<GetContentToChecksum>d__32))]
	internal static IEnumerable<Blob> GetContentToChecksum(BlobBuilder peImage, Blob checksumFixup) { }

	[IteratorStateMachine(typeof(<GetContentToSign>d__29))]
	internal static IEnumerable<Blob> GetContentToSign(BlobBuilder peImage, int peHeadersSize, int peHeaderAlignment, Blob strongNameSignatureFixup) { }

	protected private abstract PEDirectoriesBuilder GetDirectories() { }

	internal static Blob GetPrefixBlob(Blob container, Blob blob) { }

	[NullableContext(0)]
	protected ImmutableArray<Section> GetSections() { }

	internal static Blob GetSuffixBlob(Blob container, Blob blob) { }

	private static int IndexOfSection(ImmutableArray<SerializedSection> sections, SectionCharacteristics characteristics) { }

	public BlobContentId Serialize(BlobBuilder builder) { }

	protected abstract BlobBuilder SerializeSection(string name, SectionLocation location) { }

	private ImmutableArray<SerializedSection> SerializeSections() { }

	internal void Sign(BlobBuilder peImage, Blob strongNameSignatureFixup, Func<IEnumerable`1<Blob>, Byte[]> signatureProvider) { }

	private static int SumRawDataSizes(ImmutableArray<SerializedSection> sections, SectionCharacteristics characteristics) { }

	private void WriteCoffHeader(BlobBuilder builder, ImmutableArray<SerializedSection> sections, out Blob stampFixup) { }

	private void WritePEHeader(BlobBuilder builder, PEDirectoriesBuilder directories, ImmutableArray<SerializedSection> sections) { }

	private void WritePESignature(BlobBuilder builder) { }

	private static void WriteSectionHeader(BlobBuilder builder, SerializedSection serializedSection) { }

	private void WriteSectionHeaders(BlobBuilder builder, ImmutableArray<SerializedSection> serializedSections) { }

}

