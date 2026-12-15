namespace UnityEngine.Timeline;

internal struct ObjectId : IEquatable<ObjectId>, IComparable<ObjectId>
{
	public static readonly ObjectId InvalidId; //Field offset: 0x0
	private int m_IntData; //Field offset: 0x0
	[SerializeField]
	private EntityId m_Data; //Field offset: 0x0

	private static ObjectId() { }

	internal ObjectId(EntityId data) { }

	public override int CompareTo(ObjectId other) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(ObjectId other) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ObjectId left, ObjectId right) { }

	public static bool op_GreaterThan(ObjectId left, ObjectId right) { }

	public static bool op_GreaterThanOrEqual(ObjectId left, ObjectId right) { }

	public static ObjectId op_Implicit(EntityId entityId) { }

	public static EntityId op_Implicit(ObjectId objectId) { }

	public static int op_Implicit(ObjectId objectId) { }

	public static ObjectId op_Implicit(int instanceId) { }

	public static bool op_Inequality(ObjectId left, ObjectId right) { }

	public static bool op_LessThan(ObjectId left, ObjectId right) { }

	public static bool op_LessThanOrEqual(ObjectId left, ObjectId right) { }

}

