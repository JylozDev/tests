namespace Game.Global.CustomizeScene;

public class CustomizeSceneRotationModel
{
	[CompilerGenerated]
	private float <ToRotation>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private float <Rotation>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <IsAutoReturning>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private float <AutoReturnStartRotation>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private float <AutoReturnElapsedTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <NeedReset>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private bool <NeedFastReset>k__BackingField; //Field offset: 0x25
	private float _rotationVelocity; //Field offset: 0x28
	private float _smoothTime; //Field offset: 0x2C

	public private float AutoReturnElapsedTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float AutoReturnStartRotation
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool IsAutoReturning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool NeedFastReset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool NeedReset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private float Rotation
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float ToRotation
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public CustomizeSceneRotationModel() { }

	public void CalculateRotation(float deltaTime) { }

	public void ConstrainRotation(float rotationMinLimit, float rotationMaxLimit) { }

	public void ForceRotate(float toRotation) { }

	[CompilerGenerated]
	public float get_AutoReturnElapsedTime() { }

	[CompilerGenerated]
	public float get_AutoReturnStartRotation() { }

	[CompilerGenerated]
	public bool get_IsAutoReturning() { }

	[CompilerGenerated]
	public bool get_NeedFastReset() { }

	[CompilerGenerated]
	public bool get_NeedReset() { }

	[CompilerGenerated]
	public float get_Rotation() { }

	[CompilerGenerated]
	public float get_ToRotation() { }

	[CompilerGenerated]
	private void set_AutoReturnElapsedTime(float value) { }

	[CompilerGenerated]
	private void set_AutoReturnStartRotation(float value) { }

	[CompilerGenerated]
	private void set_IsAutoReturning(bool value) { }

	[CompilerGenerated]
	public void set_NeedFastReset(bool value) { }

	[CompilerGenerated]
	public void set_NeedReset(bool value) { }

	[CompilerGenerated]
	private void set_Rotation(float value) { }

	[CompilerGenerated]
	private void set_ToRotation(float value) { }

	public void SetAutoReturnRotation(float rotation, float elapsedTime) { }

	public void SetInputRotation(float targetRotation, float smoothTime) { }

	public void StartAutoReturn(float targetAngle) { }

}

