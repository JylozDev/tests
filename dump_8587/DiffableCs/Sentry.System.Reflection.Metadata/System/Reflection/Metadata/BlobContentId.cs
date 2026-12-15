namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct BlobContentId : IEquatable<BlobContentId>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public uint timestamp; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal BlobContentId <GetTimeBasedProvider>b__0(IEnumerable<Blob> content) { }

	}

	private const int Size = 20; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Guid <Guid>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly uint <Stamp>k__BackingField; //Field offset: 0x10

	public Guid Guid
	{
		[CompilerGenerated]
		 get { } //Length: 10
	}

	public bool IsDefault
	{
		 get { } //Length: 67
	}

	public uint Stamp
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public BlobContentId(Guid guid, uint stamp) { }

	public BlobContentId(ImmutableArray<Byte> id) { }

	[NullableContext(1)]
	public BlobContentId(Byte[] id) { }

	public override bool Equals(BlobContentId other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public static BlobContentId FromHash(ImmutableArray<Byte> hashCode) { }

	[NullableContext(1)]
	public static BlobContentId FromHash(Byte[] hashCode) { }

	[CompilerGenerated]
	public Guid get_Guid() { }

	public bool get_IsDefault() { }

	[CompilerGenerated]
	public uint get_Stamp() { }

	public virtual int GetHashCode() { }

	[NullableContext(1)]
	public static Func<IEnumerable`1<Blob>, BlobContentId> GetTimeBasedProvider() { }

	public static bool op_Equality(BlobContentId left, BlobContentId right) { }

	public static bool op_Inequality(BlobContentId left, BlobContentId right) { }

}

