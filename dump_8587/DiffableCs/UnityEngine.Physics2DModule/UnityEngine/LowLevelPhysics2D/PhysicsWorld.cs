namespace UnityEngine.LowLevelPhysics2D;

[IsReadOnly]
public struct PhysicsWorld : IEquatable<PhysicsWorld>
{
	internal struct DrawColors
	{
		[DefaultMember("Item")]
		private struct ConstraintGraphArray
		{
			public Color graphConstraint0; //Field offset: 0x0
			public Color graphConstraint1; //Field offset: 0x10
			public Color graphConstraint2; //Field offset: 0x20
			public Color graphConstraint3; //Field offset: 0x30
			public Color graphConstraint4; //Field offset: 0x40
			public Color graphConstraint5; //Field offset: 0x50
			public Color graphConstraint6; //Field offset: 0x60
			public Color graphConstraint7; //Field offset: 0x70
			public Color graphConstraint8; //Field offset: 0x80
			public Color graphConstraint9; //Field offset: 0x90
			public Color graphConstraint10; //Field offset: 0xA0
			public Color graphConstraint11; //Field offset: 0xB0
			public Color graphConstraint12; //Field offset: 0xC0
			public Color graphConstraint13; //Field offset: 0xD0
			public Color graphConstraint14; //Field offset: 0xE0
			public Color graphConstraint15; //Field offset: 0xF0
			public Color graphConstraint16; //Field offset: 0x100
			public Color graphConstraint17; //Field offset: 0x110
			public Color graphConstraint18; //Field offset: 0x120
			public Color graphConstraint19; //Field offset: 0x130
			public Color graphConstraint20; //Field offset: 0x140
			public Color graphConstraint21; //Field offset: 0x150
			public Color graphConstraint22; //Field offset: 0x160
			public Color graphConstraint23; //Field offset: 0x170

		}

		public Color transformAxisX; //Field offset: 0x0
		public Color transformAxisY; //Field offset: 0x10
		public Color bodyBad; //Field offset: 0x20
		public Color bodyDisabled; //Field offset: 0x30
		public Color bodyAwake; //Field offset: 0x40
		public Color bodyStatic; //Field offset: 0x50
		public Color bodyKinematic; //Field offset: 0x60
		public Color bodyTimeOfImpactEvent; //Field offset: 0x70
		public Color bodyFastCollisions; //Field offset: 0x80
		public Color bodyMovingFast; //Field offset: 0x90
		public Color bodySpeedCapped; //Field offset: 0xA0
		public Color shapeTrigger; //Field offset: 0xB0
		public Color shapeOther; //Field offset: 0xC0
		public Color shapeBounds; //Field offset: 0xD0
		public Color contactSpeculative; //Field offset: 0xE0
		public Color contactAdded; //Field offset: 0xF0
		public Color contactPersisted; //Field offset: 0x100
		public Color contactNormal; //Field offset: 0x110
		public Color contactImpulse; //Field offset: 0x120
		public Color contactFriction; //Field offset: 0x130
		public Color solverIsland; //Field offset: 0x140
		private readonly ConstraintGraphArray m_ConstraintGraph; //Field offset: 0x150

	}

	internal enum DrawContactType : int
	{
		Point = 1,
		AnchorA = 2,
		AnchorB = 3,
		Average = 4,
	}

	[Flags]
	internal enum DrawFillOptions : int
	{
		Interior = 1,
		Outline = 2,
		Orientation = 4,
		All = 7,
	}

	[Flags]
	internal enum DrawOptions : int
	{
		Off = 0,
		SelectedBodies = 1,
		SelectedShapes = 2,
		SelectedShapeBounds = 4,
		SelectedJoints = 8,
		AllBodies = 16,
		AllShapes = 32,
		AllShapeBounds = 64,
		AllJoints = 128,
		AllContactPoints = 256,
		AllContactNormal = 512,
		AllContactImpulse = 1024,
		AllContactFriction = 2048,
		AllCustom = 4096,
		AllSolverIslands = 8192,
		DefaultAll = 4256,
		DefaultSelected = 4106,
	}

	[IsReadOnly]
	public struct DrawResults
	{
		[IsReadOnly]
		internal struct CapsuleGeometryElement
		{
			public readonly PhysicsTransform transform; //Field offset: 0x0
			public readonly float radius; //Field offset: 0x10
			public readonly float length; //Field offset: 0x14
			public readonly float elementDepth; //Field offset: 0x18
			public readonly DrawFillOptions drawFillOptions; //Field offset: 0x1C
			public readonly Color color; //Field offset: 0x20

			public static int Size() { }

		}

		[IsReadOnly]
		internal struct CircleGeometryElement
		{
			public readonly PhysicsTransform transform; //Field offset: 0x0
			public readonly float radius; //Field offset: 0x10
			public readonly float elementDepth; //Field offset: 0x14
			public readonly DrawFillOptions drawFillOptions; //Field offset: 0x18
			public readonly Color color; //Field offset: 0x1C

			public static int Size() { }

		}

		[IsReadOnly]
		internal struct LineElement
		{
			public readonly PhysicsTransform transform; //Field offset: 0x0
			public readonly float length; //Field offset: 0x10
			public readonly float elementDepth; //Field offset: 0x14
			public readonly Color color; //Field offset: 0x18

			public static int Size() { }

		}

		[IsReadOnly]
		internal struct PointElement
		{
			public readonly Vector2 position; //Field offset: 0x0
			public readonly float radius; //Field offset: 0x8
			public readonly float elementDepth; //Field offset: 0xC
			public readonly Color color; //Field offset: 0x10

			public static int Size() { }

		}

		[IsReadOnly]
		internal struct PolygonGeometryElement
		{
			public readonly PhysicsTransform transform; //Field offset: 0x0
			public readonly Vector2 p0; //Field offset: 0x10
			public readonly Vector2 p1; //Field offset: 0x18
			public readonly Vector2 p2; //Field offset: 0x20
			public readonly Vector2 p3; //Field offset: 0x28
			public readonly Vector2 p4; //Field offset: 0x30
			public readonly Vector2 p5; //Field offset: 0x38
			public readonly Vector2 p6; //Field offset: 0x40
			public readonly Vector2 p7; //Field offset: 0x48
			public readonly int count; //Field offset: 0x50
			public readonly float radius; //Field offset: 0x54
			public readonly float elementDepth; //Field offset: 0x58
			public readonly DrawFillOptions drawFillOptions; //Field offset: 0x5C
			public readonly Color color; //Field offset: 0x60

			public static int Size() { }

		}

		internal readonly PhysicsBuffer m_PolygonGeometryElements; //Field offset: 0x0
		internal readonly PhysicsBuffer m_CircleGeometryElements; //Field offset: 0x10
		internal readonly PhysicsBuffer m_CapsuleGeometryElements; //Field offset: 0x20
		internal readonly PhysicsBuffer m_LineElements; //Field offset: 0x30
		internal readonly PhysicsBuffer m_PointElements; //Field offset: 0x40

		public NativeArray<CapsuleGeometryElement> capsuleGeometryArray
		{
			 get { } //Length: 87
		}

		public NativeArray<CircleGeometryElement> circleGeometryArray
		{
			 get { } //Length: 87
		}

		public NativeArray<LineElement> lineArray
		{
			 get { } //Length: 87
		}

		public NativeArray<PointElement> pointArray
		{
			 get { } //Length: 87
		}

		public NativeArray<PolygonGeometryElement> polygonGeometryArray
		{
			 get { } //Length: 86
		}

		public NativeArray<CapsuleGeometryElement> get_capsuleGeometryArray() { }

		public NativeArray<CircleGeometryElement> get_circleGeometryArray() { }

		public NativeArray<LineElement> get_lineArray() { }

		public NativeArray<PointElement> get_pointArray() { }

		public NativeArray<PolygonGeometryElement> get_polygonGeometryArray() { }

		public virtual string ToString() { }

	}

	internal enum SimulationType : int
	{
		FixedUpdate = 0,
		Update = 1,
		Script = 2,
	}

	internal enum TransformPlane : int
	{
		XY = 0,
		XZ = 1,
		ZY = 2,
	}

	internal enum TransformWriteMode : int
	{
		Off = 0,
		Fast2D = 1,
		Slow3D = 2,
	}

	internal readonly ushort m_Index1; //Field offset: 0x0
	private readonly ushort m_Generation; //Field offset: 0x2

	public static bool bypassLowLevel
	{
		 get { } //Length: 42
	}

	public static bool isRenderingAllowed
	{
		 get { } //Length: 42
	}

	public bool isValid
	{
		 get { } //Length: 53
	}

	internal static void DrawAllWorlds(PhysicsAABB drawAABB) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(PhysicsWorld other) { }

	public static bool get_bypassLowLevel() { }

	public static bool get_isRenderingAllowed() { }

	public bool get_isValid() { }

	public virtual int GetHashCode() { }

	public void SendBodyUpdateCallbacks() { }

	public void SendContactCallbacks() { }

	public void SendJointThresholdCallbacks() { }

	public void SendTriggerCallbacks() { }

	internal void SetTransformWriteTweens(ReadOnlySpan<TransformWriteTween> transformWriteTweens) { }

	public virtual string ToString() { }

}

