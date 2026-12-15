namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct DocumentNameBlobHandle : IEquatable<DocumentNameBlobHandle>
{
	private readonly int _heapOffset; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	private DocumentNameBlobHandle(int heapOffset) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(DocumentNameBlobHandle other) { }

	internal static DocumentNameBlobHandle FromOffset(int heapOffset) { }

	public bool get_IsNil() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(DocumentNameBlobHandle left, DocumentNameBlobHandle right) { }

	public static DocumentNameBlobHandle op_Explicit(BlobHandle handle) { }

	public static BlobHandle op_Implicit(DocumentNameBlobHandle handle) { }

	public static bool op_Inequality(DocumentNameBlobHandle left, DocumentNameBlobHandle right) { }

}

