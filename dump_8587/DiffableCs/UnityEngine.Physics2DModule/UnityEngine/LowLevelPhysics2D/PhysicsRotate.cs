namespace UnityEngine.LowLevelPhysics2D;

public struct PhysicsRotate : ISerializationCallbackReceiver
{
	private static readonly PhysicsRotate identityRotation; //Field offset: 0x0
	private static readonly PhysicsRotate leftRotation; //Field offset: 0x8
	private static readonly PhysicsRotate upRotation; //Field offset: 0x10
	private static readonly PhysicsRotate downRotation; //Field offset: 0x18
	public Vector2 direction; //Field offset: 0x0

	public float angle
	{
		[IsReadOnly]
		 get { } //Length: 57
	}

	public float cos
	{
		[IsReadOnly]
		 get { } //Length: 523
	}

	public static PhysicsRotate identity
	{
		 get { } //Length: 92
	}

	public bool isValid
	{
		[IsReadOnly]
		 get { } //Length: 57
	}

	public float sin
	{
		[IsReadOnly]
		 get { } //Length: 6
	}

	private static PhysicsRotate() { }

	public PhysicsRotate() { }

	public PhysicsRotate(Vector2 direction) { }

	public PhysicsRotate(float angle) { }

	[IsReadOnly]
	public float get_angle() { }

	[IsReadOnly]
	public float get_cos() { }

	public static PhysicsRotate get_identity() { }

	[IsReadOnly]
	public bool get_isValid() { }

	[IsReadOnly]
	public float get_sin() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[IsReadOnly]
	public virtual string ToString() { }

}

