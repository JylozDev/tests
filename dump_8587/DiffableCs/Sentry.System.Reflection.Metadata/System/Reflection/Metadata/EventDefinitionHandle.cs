namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct EventDefinitionHandle : IEquatable<EventDefinitionHandle>
{
	private const uint tokenType = 335544320; //Field offset: 0x0
	private const byte tokenTypeSmall = 20; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal int RowId
	{
		internal get { } //Length: 3
	}

	private EventDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(EventDefinitionHandle other) { }

	internal static EventDefinitionHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(EventDefinitionHandle left, EventDefinitionHandle right) { }

	public static EventDefinitionHandle op_Explicit(Handle handle) { }

	public static EventDefinitionHandle op_Explicit(EntityHandle handle) { }

	public static Handle op_Implicit(EventDefinitionHandle handle) { }

	public static EntityHandle op_Implicit(EventDefinitionHandle handle) { }

	public static bool op_Inequality(EventDefinitionHandle left, EventDefinitionHandle right) { }

}

