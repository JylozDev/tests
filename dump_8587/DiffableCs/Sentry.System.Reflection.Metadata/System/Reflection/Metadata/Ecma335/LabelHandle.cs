namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct LabelHandle : IEquatable<LabelHandle>
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x0

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public bool IsNil
	{
		 get { } //Length: 7
	}

	internal LabelHandle(int id) { }

	public override bool Equals(LabelHandle other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public int get_Id() { }

	public bool get_IsNil() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(LabelHandle left, LabelHandle right) { }

	public static bool op_Inequality(LabelHandle left, LabelHandle right) { }

}

