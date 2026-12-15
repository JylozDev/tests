namespace Models.Models.TransformModel;

public class CharacterTransformModel : ITransformModel, IPositionModel, IRotationModel
{
	[CompilerGenerated]
	private float <X>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private float <Y>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private float <Z>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private float <Pitch>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private float <Yaw>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private float <Roll>k__BackingField; //Field offset: 0x24

	public override float Pitch
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public override float Roll
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public override float Rx
	{
		 get { } //Length: 6
	}

	public override float Ry
	{
		 get { } //Length: 6
	}

	public override float Rz
	{
		 get { } //Length: 6
	}

	public private override float X
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override float Y
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public override float Yaw
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public private override float Z
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public CharacterTransformModel() { }

	[CompilerGenerated]
	public override float get_Pitch() { }

	[CompilerGenerated]
	public override float get_Roll() { }

	public override float get_Rx() { }

	public override float get_Ry() { }

	public override float get_Rz() { }

	[CompilerGenerated]
	public override float get_X() { }

	[CompilerGenerated]
	public override float get_Y() { }

	[CompilerGenerated]
	public override float get_Yaw() { }

	[CompilerGenerated]
	public override float get_Z() { }

	private override void Models.Models.TransformModel.ITransformModel.SetPosition(in Vector3 position) { }

	[CompilerGenerated]
	public override void set_Pitch(float value) { }

	[CompilerGenerated]
	public override void set_Roll(float value) { }

	[CompilerGenerated]
	private void set_X(float value) { }

	[CompilerGenerated]
	private void set_Y(float value) { }

	[CompilerGenerated]
	public override void set_Yaw(float value) { }

	[CompilerGenerated]
	private void set_Z(float value) { }

	public override void SetPosition(float x, float y, float z) { }

	public void SetPosition(in Vector3 position) { }

	public virtual string ToString() { }

}

