namespace Game.Battle.Entities.Grenade.Models;

public class GrenadeRotationModel
{
	public Quaternion InitialOrientation; //Field offset: 0x10
	public Vector3 AxisOfRotation; //Field offset: 0x20
	public float AngularSpeed; //Field offset: 0x2C
	public float RotationTime; //Field offset: 0x30
	public Quaternion Orientation; //Field offset: 0x34

	public GrenadeRotationModel() { }

}

