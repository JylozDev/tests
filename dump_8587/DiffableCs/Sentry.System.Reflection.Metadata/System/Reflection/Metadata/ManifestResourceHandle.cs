namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ManifestResourceHandle : IEquatable<ManifestResourceHandle>
{
	private const uint tokenType = 671088640; //Field offset: 0x0
	private const byte tokenTypeSmall = 40; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private ManifestResourceHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(ManifestResourceHandle other) { }

	internal static ManifestResourceHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ManifestResourceHandle left, ManifestResourceHandle right) { }

	public static ManifestResourceHandle op_Explicit(Handle handle) { }

	public static ManifestResourceHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(ManifestResourceHandle handle) { }

	public static EntityHandle op_Implicit(ManifestResourceHandle handle) { }

	public static bool op_Inequality(ManifestResourceHandle left, ManifestResourceHandle right) { }

}

