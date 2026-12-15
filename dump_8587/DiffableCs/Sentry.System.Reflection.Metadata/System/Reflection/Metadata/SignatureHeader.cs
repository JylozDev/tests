namespace System.Reflection.Metadata;

internal struct SignatureHeader : IEquatable<SignatureHeader>
{
	public const byte CallingConventionOrKindMask = 15; //Field offset: 0x0
	private const byte maxCallingConvention = 5; //Field offset: 0x0
	private readonly byte _rawValue; //Field offset: 0x0

	public SignatureAttributes Attributes
	{
		 get { } //Length: 6
	}

	public SignatureCallingConvention CallingConvention
	{
		 get { } //Length: 27
	}

	public bool HasExplicitThis
	{
		 get { } //Length: 7
	}

	public bool IsGeneric
	{
		 get { } //Length: 7
	}

	public bool IsInstance
	{
		 get { } //Length: 7
	}

	public SignatureKind Kind
	{
		 get { } //Length: 23
	}

	public byte RawValue
	{
		 get { } //Length: 4
	}

	public SignatureHeader(byte rawValue) { }

	public SignatureHeader(SignatureKind kind, SignatureCallingConvention convention, SignatureAttributes attributes) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(SignatureHeader other) { }

	public SignatureAttributes get_Attributes() { }

	public SignatureCallingConvention get_CallingConvention() { }

	public bool get_HasExplicitThis() { }

	public bool get_IsGeneric() { }

	public bool get_IsInstance() { }

	public SignatureKind get_Kind() { }

	public byte get_RawValue() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(SignatureHeader left, SignatureHeader right) { }

	public static bool op_Inequality(SignatureHeader left, SignatureHeader right) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

