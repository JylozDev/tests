namespace Game.Global;

[Extension]
public static class GlobalExtensions
{

	[Extension]
	public static Quaternion ToQuaternion(IRotationModel rotationModel) { }

	[Extension]
	public static Vector3 ToSystemVector3(IPositionModel vec) { }

	[Extension]
	public static Vector3 ToVector3(IPositionModel vec) { }

}

