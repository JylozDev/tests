namespace UnityEngine.Splines;

public interface IExtrudeShape
{

	public int SideCount
	{
		 get { } //Length: 0
	}

	public int get_SideCount() { }

	public float2 GetPosition(float t, int index) { }

	public void SetSegment(int index, float t, float3 position, float3 tangent, float3 up) { }

	public void Setup(ISpline path, int segmentCount) { }

}

