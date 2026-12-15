namespace Game.Global.CustomizeScene;

public class CustomizeSceneRotationView : MonoBehaviour, ISerializationCallbackReceiver, ICustomizeSceneRotationView
{
	internal class RotateByCamera
	{
		[CompilerGenerated]
		[SerializeField]
		private T <CameraType>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[SerializeField]
		private float <Rotation>k__BackingField; //Field offset: 0x0

		public private T CameraType
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private float Rotation
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public RotateByCamera() { }

		[CompilerGenerated]
		public T get_CameraType() { }

		[CompilerGenerated]
		public float get_Rotation() { }

		[CompilerGenerated]
		private void set_CameraType(T value) { }

		[CompilerGenerated]
		private void set_Rotation(float value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private RotateByCamera<T>[] <Rotates>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private Transform <RotationContainer>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private float <DefaultRotation>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Header("Scene")]
	[SerializeField]
	private float <RotationSensitivity>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <SmoothTime>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private float <InertiaTime>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Min(0)]
	[SerializeField]
	private float <ResetRotationDuration>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <ResetRotationCurve>k__BackingField; //Field offset: 0x0
	private readonly Dictionary<T, Single> _rotationsByCameraType; //Field offset: 0x0
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<T, Single> <RotationsByCameraType>k__BackingField; //Field offset: 0x0

	public private float DefaultRotation
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override float InertiaTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override AnimationCurve ResetRotationCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override float ResetRotationDuration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private RotateByCamera<T>[] Rotates
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform RotationContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnlyDictionaryNonAlloc<T, Single> RotationsByCameraType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override float RotationSensitivity
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override float SmoothTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public CustomizeSceneRotationView`1() { }

	[CompilerGenerated]
	public float get_DefaultRotation() { }

	[CompilerGenerated]
	public override float get_InertiaTime() { }

	[CompilerGenerated]
	public override AnimationCurve get_ResetRotationCurve() { }

	[CompilerGenerated]
	public override float get_ResetRotationDuration() { }

	[CompilerGenerated]
	public RotateByCamera<T>[] get_Rotates() { }

	[CompilerGenerated]
	public Transform get_RotationContainer() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<T, Single> get_RotationsByCameraType() { }

	[CompilerGenerated]
	public override float get_RotationSensitivity() { }

	[CompilerGenerated]
	public override float get_SmoothTime() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_DefaultRotation(float value) { }

	[CompilerGenerated]
	private void set_InertiaTime(float value) { }

	[CompilerGenerated]
	private void set_ResetRotationCurve(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_ResetRotationDuration(float value) { }

	[CompilerGenerated]
	private void set_Rotates(RotateByCamera<T>[] value) { }

	[CompilerGenerated]
	private void set_RotationContainer(Transform value) { }

	[CompilerGenerated]
	private void set_RotationsByCameraType(ReadOnlyDictionaryNonAlloc<T, Single> value) { }

	[CompilerGenerated]
	private void set_RotationSensitivity(float value) { }

	[CompilerGenerated]
	private void set_SmoothTime(float value) { }

}

