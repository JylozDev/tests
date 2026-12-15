namespace UnityEngine.LowLevelPhysics2D;

[IsReadOnly]
public struct PhysicsBody : IEquatable<PhysicsBody>
{
	[Flags]
	internal enum BodyConstraints : int
	{
		None = 0,
		PositionX = 1,
		PositionY = 2,
		Rotation = 4,
		Position = 3,
		All = 7,
	}

	internal enum BodyType : int
	{
		Dynamic = 0,
		Kinematic = 1,
		Static = 2,
	}

	internal enum TransformWriteMode : int
	{
		Current = 0,
		Interpolate = 1,
		Extrapolate = 2,
		Off = 3,
	}

	internal struct TransformWriteTween
	{
		private PhysicsBody m_Body; //Field offset: 0x0
		private TransformWriteMode m_TransformWriteMode; //Field offset: 0x8
		private PhysicsTransform m_PhysicsTransform; //Field offset: 0xC
		private Vector2 m_LinearVelocity; //Field offset: 0x1C
		private float m_AngularVelocity; //Field offset: 0x24
		private Vector3 m_PositionFrom; //Field offset: 0x28
		private Quaternion m_RotationFrom; //Field offset: 0x34

		public float angularVelocity
		{
			[IsReadOnly]
			 get { } //Length: 6
		}

		public PhysicsBody body
		{
			[IsReadOnly]
			 get { } //Length: 4
		}

		public Vector2 linearVelocity
		{
			[IsReadOnly]
			 get { } //Length: 19
		}

		public PhysicsTransform physicsTransform
		{
			[IsReadOnly]
			 get { } //Length: 11
		}

		public Vector3 positionFrom
		{
			[IsReadOnly]
			 get { } //Length: 19
			 set { } //Length: 16
		}

		public Quaternion rotationFrom
		{
			[IsReadOnly]
			 get { } //Length: 11
			 set { } //Length: 8
		}

		public TransformWriteMode transformWriteMode
		{
			[IsReadOnly]
			 get { } //Length: 4
		}

		[IsReadOnly]
		public float get_angularVelocity() { }

		[IsReadOnly]
		public PhysicsBody get_body() { }

		[IsReadOnly]
		public Vector2 get_linearVelocity() { }

		[IsReadOnly]
		public PhysicsTransform get_physicsTransform() { }

		[IsReadOnly]
		public Vector3 get_positionFrom() { }

		[IsReadOnly]
		public Quaternion get_rotationFrom() { }

		[IsReadOnly]
		public TransformWriteMode get_transformWriteMode() { }

		public void set_positionFrom(Vector3 value) { }

		public void set_rotationFrom(Quaternion value) { }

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

	public BodyType type
	{
		 get { } //Length: 55
	}

	public virtual bool Equals(object obj) { }

	public override bool Equals(PhysicsBody other) { }

	public object get_callbackTarget() { }

	public bool get_isValid() { }

	public BodyType get_type() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

