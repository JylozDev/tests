namespace Game.Battle.Target;

public struct InteractAngle : ISerializationCallbackReceiver
{
	[Range(0, 180)]
	[SerializeField]
	private float _angle; //Field offset: 0x0
	[CompilerGenerated]
	private float <Cos>k__BackingField; //Field offset: 0x4

	public private float Cos
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public float Value
	{
		 get { } //Length: 523
	}

	public InteractAngle(float angle) { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_Cos() { }

	public float get_Value() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Cos(float value) { }

}

