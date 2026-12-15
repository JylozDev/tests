namespace Game.Rendering.SDFEffects.SDFs;

public struct BoxSdf
{
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Transform that the box's center, orientation, and size are relative to. Uses local position, rotation, and scale relative to the emitter when unset.")]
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
	private Vector3 <Size>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Use this box's effect type instead of the emitter's effect type.")]
	private bool <OverrideEffectType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private SDFEffectType <Type>k__BackingField; //Field offset: 0x3C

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

	public private bool OverrideEffectType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Transform RelativeTransform
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private Vector3 Size
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private SDFEffectType Type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public BoxSdf(Vector3 localCenter, Vector3 size, Transform relativeTransform = null, bool overrideEffectType = false, SDFEffectType type = 0) { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_LocalCenter() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_LocalRotation() { }

	public Vector3 get_LocalScale() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_OverrideEffectType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Transform get_RelativeTransform() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_Size() { }

	[CompilerGenerated]
	[IsReadOnly]
	public SDFEffectType get_Type() { }

	[CompilerGenerated]
	private void set_LocalCenter(Vector3 value) { }

	[CompilerGenerated]
	private void set_LocalRotation(Vector3 value) { }

	[CompilerGenerated]
	private void set_OverrideEffectType(bool value) { }

	[CompilerGenerated]
	private void set_RelativeTransform(Transform value) { }

	[CompilerGenerated]
	private void set_Size(Vector3 value) { }

	[CompilerGenerated]
	private void set_Type(SDFEffectType value) { }

}

