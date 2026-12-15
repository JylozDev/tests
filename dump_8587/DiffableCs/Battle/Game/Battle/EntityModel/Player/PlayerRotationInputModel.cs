namespace Game.Battle.EntityModel.Player;

public class PlayerRotationInputModel : IRotationModel
{
	private float _yaw; //Field offset: 0x10
	private float _pitch; //Field offset: 0x14
	private float _roll; //Field offset: 0x18
	[CompilerGenerated]
	private Quaternion <Rotation>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private Vector2 <Look>k__BackingField; //Field offset: 0x2C

	private override float Game.Global.Character.IRotationModel.Pitch
	{
		private get { } //Length: 6
		private set { } //Length: 247
	}

	private override float Game.Global.Character.IRotationModel.Roll
	{
		private get { } //Length: 6
		private set { } //Length: 247
	}

	private override float Game.Global.Character.IRotationModel.Yaw
	{
		private get { } //Length: 6
		private set { } //Length: 247
	}

	public Vector2 Look
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public float Pitch
	{
		 get { } //Length: 6
	}

	public float Roll
	{
		 get { } //Length: 6
	}

	public private Quaternion Rotation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public float Yaw
	{
		 get { } //Length: 6
	}

	public PlayerRotationInputModel() { }

	private override float Game.Global.Character.IRotationModel.get_Pitch() { }

	private override float Game.Global.Character.IRotationModel.get_Roll() { }

	private override float Game.Global.Character.IRotationModel.get_Yaw() { }

	private override void Game.Global.Character.IRotationModel.set_Pitch(float value) { }

	private override void Game.Global.Character.IRotationModel.set_Roll(float value) { }

	private override void Game.Global.Character.IRotationModel.set_Yaw(float value) { }

	[CompilerGenerated]
	public Vector2 get_Look() { }

	public float get_Pitch() { }

	public float get_Roll() { }

	[CompilerGenerated]
	public Quaternion get_Rotation() { }

	public float get_Yaw() { }

	[CompilerGenerated]
	public void set_Look(Vector2 value) { }

	[CompilerGenerated]
	private void set_Rotation(Quaternion value) { }

	public void SetRotation(float yaw, float pitch, float roll = 0) { }

	public void SetRotation(Quaternion rotation) { }

}

