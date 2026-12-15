namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct DeclarativeSecurityAttribute
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	public DeclarativeSecurityAction Action
	{
		 get { } //Length: 42
	}

	public EntityHandle Parent
	{
		 get { } //Length: 42
	}

	public BlobHandle PermissionSet
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal DeclarativeSecurityAttribute(MetadataReader reader, int rowId) { }

	public DeclarativeSecurityAction get_Action() { }

	public EntityHandle get_Parent() { }

	public BlobHandle get_PermissionSet() { }

}

