namespace Tripolygon.UModelerX.Runtime;

public struct UMXCurveMeshUVData
{
	[SerializeField]
	public Vector2 shift; //Field offset: 0x0
	[SerializeField]
	public float rotation; //Field offset: 0x8
	[SerializeField]
	public Vector2 scale; //Field offset: 0xC
	[SerializeField]
	public Vector2[] curveUV; //Field offset: 0x18

	public UMXCurveMeshUVData(Vector2[] newUV) { }

	public UMXCurveMeshUVData(UMXCurveMeshUVData newData) { }

	public void Reset() { }

}

