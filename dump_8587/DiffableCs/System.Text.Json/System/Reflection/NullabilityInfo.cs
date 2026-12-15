namespace System.Reflection;

internal sealed class NullabilityInfo
{
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private NullabilityState <ReadState>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private NullabilityState <WriteState>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly NullabilityInfo <ElementType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly NullabilityInfo[] <GenericTypeArguments>k__BackingField; //Field offset: 0x28

	public NullabilityInfo ElementType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public NullabilityInfo[] GenericTypeArguments
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public internal NullabilityState ReadState
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public internal NullabilityState WriteState
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal NullabilityInfo(Type type, NullabilityState readState, NullabilityState writeState, NullabilityInfo elementType, NullabilityInfo[] typeArguments) { }

	[CompilerGenerated]
	public NullabilityInfo get_ElementType() { }

	[CompilerGenerated]
	public NullabilityInfo[] get_GenericTypeArguments() { }

	[CompilerGenerated]
	public NullabilityState get_ReadState() { }

	[CompilerGenerated]
	public Type get_Type() { }

	[CompilerGenerated]
	public NullabilityState get_WriteState() { }

	[CompilerGenerated]
	internal void set_ReadState(NullabilityState value) { }

	[CompilerGenerated]
	internal void set_WriteState(NullabilityState value) { }

}

