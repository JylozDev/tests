namespace System.Reflection.PortableExecutable;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DebugDirectoryBuilder
{
	private struct Entry
	{
		public uint Stamp; //Field offset: 0x0
		public uint Version; //Field offset: 0x4
		public DebugDirectoryEntryType Type; //Field offset: 0x8
		public int DataSize; //Field offset: 0xC

	}

	private readonly List<Entry> _entries; //Field offset: 0x10
	private readonly BlobBuilder _dataBuilder; //Field offset: 0x18

	internal int Size
	{
		internal get { } //Length: 219
	}

	internal int TableSize
	{
		internal get { } //Length: 61
	}

	public DebugDirectoryBuilder() { }

	public void AddCodeViewEntry(string pdbPath, BlobContentId pdbContentId, ushort portablePdbVersion) { }

	internal void AddCodeViewEntry(string pdbPath, BlobContentId pdbContentId, ushort portablePdbVersion, int age) { }

	public void AddEmbeddedPortablePdbEntry(BlobBuilder debugMetadata, ushort portablePdbVersion) { }

	internal void AddEntry(DebugDirectoryEntryType type, uint version, uint stamp, int dataSize) { }

	public void AddEntry(DebugDirectoryEntryType type, uint version, uint stamp) { }

	public void AddEntry(DebugDirectoryEntryType type, uint version, uint stamp, TData data, Action<BlobBuilder, TData> dataSerializer) { }

	[NullableContext(0)]
	public void AddPdbChecksumEntry(string algorithmName, ImmutableArray<Byte> checksum) { }

	public void AddReproducibleEntry() { }

	internal int get_Size() { }

	internal int get_TableSize() { }

	internal void Serialize(BlobBuilder builder, SectionLocation sectionLocation, int sectionOffset) { }

	private static int WriteCodeViewData(BlobBuilder builder, string pdbPath, Guid pdbGuid, int age) { }

	private static int WriteEmbeddedPortablePdbData(BlobBuilder builder, BlobBuilder debugMetadata) { }

	private static int WritePdbChecksumData(BlobBuilder builder, string algorithmName, ImmutableArray<Byte> checksum) { }

}

