namespace Models.Physics.PhysicsBodies;

[BinarySerializable]
[IsReadOnly]
public struct PhysicsBodyId : IEquatable<PhysicsBodyId>
{
	private const int _nullValue = -1; //Field offset: 0x0
	private const PhysicsBodyIdType _nullType = 0; //Field offset: 0x0
	public static readonly PhysicsBodyId Null; //Field offset: 0x0
	public readonly int Value; //Field offset: 0x0
	public readonly PhysicsBodyIdType Type; //Field offset: 0x4

	public bool IsNull
	{
		 get { } //Length: 7
	}

	public bool IsValid
	{
		 get { } //Length: 188
	}

	private static PhysicsBodyId() { }

	public PhysicsBodyId(int value, PhysicsBodyIdType type) { }

	public override bool Equals(PhysicsBodyId other) { }

	public virtual bool Equals(object obj) { }

	public bool get_IsNull() { }

	public bool get_IsValid() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(PhysicsBodyId left, PhysicsBodyId right) { }

	public static bool op_Inequality(PhysicsBodyId left, PhysicsBodyId right) { }

	public virtual string ToString() { }

}

