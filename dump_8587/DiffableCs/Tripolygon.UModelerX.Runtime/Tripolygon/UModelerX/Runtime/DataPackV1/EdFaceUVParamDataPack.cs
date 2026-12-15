namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct EdFaceUVParamDataPack
{
	[Key(0)]
	public int faceID; //Field offset: 0x0
	[Key(1)]
	public Int32[] uvParameterType; //Field offset: 0x8
	[Key(2)]
	public Int32[] uvChannel; //Field offset: 0x10
	[Key(3)]
	public Vector2[] uvShifts; //Field offset: 0x18
	[Key(4)]
	public Vector2[] uvScales; //Field offset: 0x20
	[Key(5)]
	public Single[] uvRotations; //Field offset: 0x28

	public EdFaceUVParam Deserialize() { }

	public void Serialize(EdFaceUVParam faceUVParam) { }

}

