namespace Game.Rendering.SDFEffects.SDFs;

public struct CylinderSdf
{
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Transform that the cylinder's center, axis, and size are relative to. Uses local position, rotation, and scale relative to the emitter when unset.")]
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
	[SerializeField]
	private Vector3 <LocalAxis>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[Min(0)]
	[SerializeField]
	private float <Radius>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Min(0)]
	[SerializeField]
	private float <Height>k__BackingField; //Field offset: 0x3C

	public private float Height
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Vector3 LocalAxis
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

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

	public CylinderSdf(Vector3 localCenter, float radius, float height, Transform relativeTransform = null) { }

	public CylinderSdf(Vector3 localCenter, Vector3 localAxis, float radius, float height, Transform relativeTransform = null) { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_Height() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_LocalAxis() { }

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
	private void set_Height(float value) { }

	[CompilerGenerated]
	private void set_LocalAxis(Vector3 value) { }

	[CompilerGenerated]
	private void set_LocalCenter(Vector3 value) { }

	[CompilerGenerated]
	private void set_LocalRotation(Vector3 value) { }

	[CompilerGenerated]
	private void set_Radius(float value) { }

	[CompilerGenerated]
	private void set_RelativeTransform(Transform value) { }

}

