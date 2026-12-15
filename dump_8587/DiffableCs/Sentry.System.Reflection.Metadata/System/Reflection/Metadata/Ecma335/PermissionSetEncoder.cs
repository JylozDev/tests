namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct PermissionSetEncoder
{
	[CompilerGenerated]
	private readonly BlobBuilder <Builder>k__BackingField; //Field offset: 0x0

	public BlobBuilder Builder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public PermissionSetEncoder(BlobBuilder builder) { }

	[NullableContext(0)]
	public PermissionSetEncoder AddPermission(string typeName, ImmutableArray<Byte> encodedArguments) { }

	public PermissionSetEncoder AddPermission(string typeName, BlobBuilder encodedArguments) { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

}

