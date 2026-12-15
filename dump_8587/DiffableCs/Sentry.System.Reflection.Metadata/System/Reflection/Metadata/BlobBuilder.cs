namespace System.Reflection.Metadata;

[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
[Nullable(0)]
[NullableContext(1)]
internal class BlobBuilder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<BlobBuilder, String> <>9__86_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <GetDebuggerDisplay>b__86_0(BlobBuilder chunk) { }

	}

	[NullableContext(0)]
	internal struct Blobs : IEnumerable<Blob>, IEnumerable, IEnumerator<Blob>, IEnumerator, IDisposable
	{
		private Chunks _chunks; //Field offset: 0x0

		public override Blob Current
		{
			 get { } //Length: 107
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 132
		}

		[NullableContext(1)]
		internal Blobs(BlobBuilder builder) { }

		public override Blob get_Current() { }

		public Blobs GetEnumerator() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override IEnumerator<Blob> System.Collections.Generic.IEnumerable<System.Reflection.Metadata.Blob>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.IDisposable.Dispose() { }

	}

	[NullableContext(0)]
	public struct Chunks : IEnumerable<BlobBuilder>, IEnumerable, IEnumerator<BlobBuilder>, IEnumerator, IDisposable
	{
		private readonly BlobBuilder _head; //Field offset: 0x0
		private BlobBuilder _next; //Field offset: 0x8
		private BlobBuilder _currentOpt; //Field offset: 0x10

		[Nullable(1)]
		public override BlobBuilder Current
		{
			[NullableContext(1)]
			 get { } //Length: 5
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 5
		}

		[NullableContext(1)]
		internal Chunks(BlobBuilder builder) { }

		[NullableContext(1)]
		public override BlobBuilder get_Current() { }

		public Chunks GetEnumerator() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override IEnumerator<BlobBuilder> System.Collections.Generic.IEnumerable<System.Reflection.Metadata.BlobBuilder>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.IDisposable.Dispose() { }

	}

	internal const int DefaultChunkSize = 256; //Field offset: 0x0
	internal const int MinChunkSize = 16; //Field offset: 0x0
	private const uint IsFrozenMask = 2147483648; //Field offset: 0x0
	private BlobBuilder _nextOrPrevious; //Field offset: 0x10
	private int _previousLengthOrFrozenSuffixLengthDelta; //Field offset: 0x18
	private Byte[] _buffer; //Field offset: 0x20
	private uint _length; //Field offset: 0x28

	protected private int ChunkCapacity
	{
		private get { } //Length: 26
	}

	public int Count
	{
		 get { } //Length: 11
	}

	private BlobBuilder FirstChunk
	{
		private get { } //Length: 27
	}

	protected int FreeBytes
	{
		 get { } //Length: 35
	}

	private uint FrozenLength
	{
		private get { } //Length: 9
	}

	private bool IsHead
	{
		private get { } //Length: 9
	}

	private int Length
	{
		private get { } //Length: 8
	}

	private int PreviousLength
	{
		private get { } //Length: 4
		private set { } //Length: 4
	}

	public BlobBuilder(int capacity = 256) { }

	private void AddLength(int value) { }

	public void Align(int alignment) { }

	protected override BlobBuilder AllocateChunk(int minimalSize) { }

	private void CheckInvariants() { }

	public void Clear() { }

	internal void ClearChunk() { }

	public bool ContentEquals(BlobBuilder other) { }

	private static string Display(Byte[] bytes, int length) { }

	private void Expand(int newLength) { }

	protected void Free() { }

	protected override void FreeChunk() { }

	protected private int get_ChunkCapacity() { }

	public int get_Count() { }

	private BlobBuilder get_FirstChunk() { }

	protected int get_FreeBytes() { }

	private uint get_FrozenLength() { }

	private bool get_IsHead() { }

	private int get_Length() { }

	private int get_PreviousLength() { }

	public Blobs GetBlobs() { }

	internal Chunks GetChunks() { }

	internal string GetDebuggerDisplay() { }

	public void LinkPrefix(BlobBuilder prefix) { }

	public void LinkSuffix(BlobBuilder suffix) { }

	public void PadTo(int position) { }

	public Blob ReserveBytes(int byteCount) { }

	private int ReserveBytesImpl(int byteCount) { }

	private int ReserveBytesPrimitive(int byteCount) { }

	private void set_PreviousLength(int value) { }

	public Byte[] ToArray(int start, int byteCount) { }

	public Byte[] ToArray() { }

	[NullableContext(0)]
	public ImmutableArray<Byte> ToImmutableArray() { }

	[NullableContext(0)]
	public ImmutableArray<Byte> ToImmutableArray(int start, int byteCount) { }

	public int TryWriteBytes(Stream source, int byteCount) { }

	public void WriteBoolean(bool value) { }

	public void WriteByte(byte value) { }

	public void WriteBytes(byte value, int byteCount) { }

	[NullableContext(0)]
	public void WriteBytes(ImmutableArray<Byte> buffer) { }

	[NullableContext(0)]
	public void WriteBytes(ImmutableArray<Byte> buffer, int start, int byteCount) { }

	public void WriteBytes(Byte[] buffer) { }

	public void WriteBytes(Byte[] buffer, int start, int byteCount) { }

	[NullableContext(0)]
	public void WriteBytes(Byte* buffer, int byteCount) { }

	private void WriteBytesUnchecked(Byte* buffer, int byteCount) { }

	public void WriteCompressedInteger(int value) { }

	public void WriteCompressedSignedInteger(int value) { }

	[NullableContext(2)]
	public void WriteConstant(object value) { }

	public void WriteContentTo(ref BlobWriter destination) { }

	public void WriteContentTo(Stream destination) { }

	public void WriteContentTo(BlobBuilder destination) { }

	public void WriteDateTime(DateTime value) { }

	public void WriteDecimal(decimal value) { }

	public void WriteDouble(double value) { }

	public void WriteGuid(Guid value) { }

	public void WriteInt16(short value) { }

	public void WriteInt16BE(short value) { }

	public void WriteInt32(int value) { }

	public void WriteInt32BE(int value) { }

	public void WriteInt64(long value) { }

	public void WriteReference(int reference, bool isSmall) { }

	public void WriteSByte(sbyte value) { }

	[NullableContext(2)]
	public void WriteSerializedString(string value) { }

	public void WriteSingle(float value) { }

	public void WriteUInt16(ushort value) { }

	public void WriteUInt16BE(ushort value) { }

	public void WriteUInt32(uint value) { }

	public void WriteUInt32BE(uint value) { }

	public void WriteUInt64(ulong value) { }

	public void WriteUserString(string value) { }

	public void WriteUTF16(string value) { }

	public void WriteUTF16(Char[] value) { }

	internal void WriteUTF8(string str, int start, int length, bool allowUnpairedSurrogates, bool prependSize) { }

	public void WriteUTF8(string value, bool allowUnpairedSurrogates = true) { }

}

