namespace UnityEngine.LowLevelPhysics2D;

[IsReadOnly]
public struct PhysicsShape : IEquatable<PhysicsShape>
{
	internal struct ContactFilter
	{
		public static PhysicsMask DefaultCategories; //Field offset: 0x0
		public static PhysicsMask DefaultContacts; //Field offset: 0x8
		public static ContactFilter Everything; //Field offset: 0x10
		public static ContactFilter defaultFilter; //Field offset: 0x28
		[SerializeField]
		internal PhysicsMask m_Categories; //Field offset: 0x0
		[SerializeField]
		internal PhysicsMask m_Contacts; //Field offset: 0x8
		[SerializeField]
		internal int m_GroupIndex; //Field offset: 0x10

		private static ContactFilter() { }

		public ContactFilter(PhysicsMask categories, PhysicsMask contacts, int groupIndex = 0) { }

	}

	[IsReadOnly]
	internal struct ContactId
	{
		private readonly int m_IndexId; //Field offset: 0x0
		private readonly ushort m_WorldId; //Field offset: 0x4
		private readonly ushort m_Padding; //Field offset: 0x6
		private readonly int m_GenerationId; //Field offset: 0x8

		public bool isValid
		{
			 get { } //Length: 64
		}

		public bool get_isValid() { }

		public virtual string ToString() { }

	}

	internal struct MoverData
	{
		[Min(0)]
		[SerializeField]
		private float m_PushLimit; //Field offset: 0x0
		[SerializeField]
		private bool m_ClipVelocity; //Field offset: 0x4

		public MoverData() { }

	}

	internal enum ShapeType : int
	{
		Circle = 0,
		Capsule = 1,
		Segment = 2,
		Polygon = 3,
		ChainSegment = 4,
	}

	internal struct SurfaceMaterial
	{
		internal enum MixingMode : int
		{
			Average = 0,
			Mean = 1,
			Multiply = 2,
			Minimum = 3,
			Maximum = 4,
		}

		[Min(0)]
		[SerializeField]
		private float m_Friction; //Field offset: 0x0
		[Min(0)]
		[SerializeField]
		private float m_Bounciness; //Field offset: 0x4
		[FormerlySerializedAs("m_FrictionCombine")]
		[SerializeField]
		private MixingMode m_FrictionMixing; //Field offset: 0x8
		[FormerlySerializedAs("m_BouncinessCombine")]
		[SerializeField]
		private MixingMode m_BouncinessMixing; //Field offset: 0xC
		[Range(0, 65535)]
		[SerializeField]
		private ushort m_FrictionPriority; //Field offset: 0x10
		[Range(0, 65535)]
		[SerializeField]
		private ushort m_BouncinessPriority; //Field offset: 0x12
		[Min(0)]
		[SerializeField]
		private float m_RollingResistance; //Field offset: 0x14
		[SerializeField]
		private float m_TangentSpeed; //Field offset: 0x18
		[SerializeField]
		private Color32 m_CustomColor; //Field offset: 0x1C

		public static SurfaceMaterial Default
		{
			 get { } //Length: 86
		}

		public SurfaceMaterial() { }

		public static SurfaceMaterial get_Default() { }

	}

	private readonly int m_Index1; //Field offset: 0x0
	private readonly ushort m_World0; //Field offset: 0x4
	private readonly ushort m_Generation; //Field offset: 0x6

	public object callbackTarget
	{
		 get { } //Length: 55
	}

	public bool isValid
	{
		 get { } //Length: 55
	}

	public ShapeType shapeType
	{
		 get { } //Length: 55
	}

	public virtual bool Equals(object obj) { }

	public override bool Equals(PhysicsShape other) { }

	public object get_callbackTarget() { }

	public bool get_isValid() { }

	public ShapeType get_shapeType() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

