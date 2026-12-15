namespace UnityEngine;

[NativeClass("EntityId")]
[UsedByNativeCode]
public struct EntityId : IEquatable<EntityId>, IComparable<EntityId>
{
	[SerializeField]
	private int m_Data; //Field offset: 0x0

	public static EntityId None
	{
		 get { } //Length: 3
	}

	public override int CompareTo(EntityId other) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(EntityId other) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.AnimationModule", "UnityEngine.TextCoreTextEngineModule"})]
	internal static EntityId From(int input) { }

	public static EntityId get_None() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(EntityId left, EntityId right) { }

	public static bool op_GreaterThan(EntityId left, EntityId right) { }

	public static bool op_GreaterThanOrEqual(EntityId left, EntityId right) { }

	public static int op_Implicit(EntityId entityId) { }

	public static EntityId op_Implicit(int intValue) { }

	public static bool op_Inequality(EntityId left, EntityId right) { }

	public static bool op_LessThan(EntityId left, EntityId right) { }

	public static bool op_LessThanOrEqual(EntityId left, EntityId right) { }

	public virtual string ToString() { }

}

