namespace Models.Utils.Extensions;

public static class TypeCastExtensions
{

	public static Quaternion ToSystemQuaternion(in quaternion q) { }

	public static Vector3 ToSystemVector3(in float3 v) { }

	public static quaternion ToUnityMathQuaternion(in Quaternion q) { }

	public static float3 ToUnityMathVector3(in Vector3 v) { }

}

