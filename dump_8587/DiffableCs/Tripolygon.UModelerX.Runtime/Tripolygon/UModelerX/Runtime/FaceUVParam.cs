namespace Tripolygon.UModelerX.Runtime;

public struct FaceUVParam
{
	internal enum FaceUVParamType : int
	{
		Box = 0,
		Cylinder = 1,
		Sphere = 2,
		Triplanar = 3,
		Planar = 4,
	}

	[SerializeField]
	public FaceUVParamType uvParamType; //Field offset: 0x0
	[SerializeField]
	public int uvChannel; //Field offset: 0x4
	[SerializeField]
	public Vector2 uvScale; //Field offset: 0x8
	[SerializeField]
	public Vector2 uvShift; //Field offset: 0x10
	[SerializeField]
	public float uvRotation; //Field offset: 0x18
	[SerializeField]
	public float uvFloatParameter1; //Field offset: 0x1C

}

