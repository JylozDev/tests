namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct EditAndContinueLogEntry : IEquatable<EditAndContinueLogEntry>
{
	[CompilerGenerated]
	private readonly EntityHandle <Handle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly EditAndContinueOperation <Operation>k__BackingField; //Field offset: 0x4

	public EntityHandle Handle
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public EditAndContinueOperation Operation
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public EditAndContinueLogEntry(EntityHandle handle, EditAndContinueOperation operation) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(EditAndContinueLogEntry other) { }

	[CompilerGenerated]
	public EntityHandle get_Handle() { }

	[CompilerGenerated]
	public EditAndContinueOperation get_Operation() { }

	public virtual int GetHashCode() { }

}

