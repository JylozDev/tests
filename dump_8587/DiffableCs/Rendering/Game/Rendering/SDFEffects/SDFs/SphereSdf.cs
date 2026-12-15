namespace Game.Rendering.SDFEffects.SDFs;

public struct SphereSdf
{
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Transform that the sphere's center and radius are relative to. Uses local position, rotation, and scale relative to the emitter when unset.")]
	private Transform <RelativeTransform>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <LocalCenter>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <LocalRotation>k__BackingField; //Field offset: 0x14
	[HideInInspector]
	[SerializeField]
	private Vector3 _localScaleOffset; //Field offset: 0x20
	[CompilerGenerated]
	[Min(0)]
	[SerializeField]
	private float <Radius>k__BackingField; //Field offset: 0x2C

	public private Vector3 LocalCenter
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Vector3 LocalRotation
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public Vector3 LocalScale
	{
		 get { } //Length: 124
	}

	public private float Radius
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Transform RelativeTransform
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public SphereSdf(Vector3 localCenter, float radius, Transform relativeTransform = null) { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_LocalCenter() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_LocalRotation() { }

	public Vector3 get_LocalScale() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_Radius() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Transform get_RelativeTransform() { }

	[CompilerGenerated]
	private void set_LocalCenter(Vector3 value) { }

	[CompilerGenerated]
	private void set_LocalRotation(Vector3 value) { }

	[CompilerGenerated]
	private void set_Radius(float value) { }

	[CompilerGenerated]
	private void set_RelativeTransform(Transform value) { }

}

