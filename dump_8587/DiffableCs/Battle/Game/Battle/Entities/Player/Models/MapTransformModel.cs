namespace Game.Battle.Entities.Player.Models;

public class MapTransformModel : IPositionModel, IRotationModel
{
	[CompilerGenerated]
	private float <X>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private float <Z>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private float <Yaw>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private float <Pitch>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private float <Roll>k__BackingField; //Field offset: 0x20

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

	public private override float X
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public override float Y
	{
		 get { } //Length: 4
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

	public MapTransformModel() { }

	[CompilerGenerated]
	public override float get_Pitch() { }

	[CompilerGenerated]
	public override float get_Roll() { }

	[CompilerGenerated]
	public override float get_X() { }

	public override float get_Y() { }

	[CompilerGenerated]
	public override float get_Yaw() { }

	[CompilerGenerated]
	public override float get_Z() { }

	public void Set(float positionX, float positionZ) { }

	[CompilerGenerated]
	public override void set_Pitch(float value) { }

	[CompilerGenerated]
	public override void set_Roll(float value) { }

	[CompilerGenerated]
	private void set_X(float value) { }

	[CompilerGenerated]
	public override void set_Yaw(float value) { }

	[CompilerGenerated]
	private void set_Z(float value) { }

	public void SetRotate(float deltaAngle) { }

}

