namespace UnityEngine.Splines;

public class EmbeddedSplineData
{
	[SerializeField]
	private SplineContainer m_Container; //Field offset: 0x10
	[SerializeField]
	private int m_SplineIndex; //Field offset: 0x18
	[SerializeField]
	private EmbeddedSplineDataType m_Type; //Field offset: 0x1C
	[SerializeField]
	private string m_Key; //Field offset: 0x20

	public SplineContainer Container
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public string Key
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public int SplineIndex
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public EmbeddedSplineDataType Type
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public EmbeddedSplineData(string key, EmbeddedSplineDataType type, SplineContainer container = null, int splineIndex = 0) { }

	public EmbeddedSplineData() { }

	public SplineContainer get_Container() { }

	public string get_Key() { }

	public int get_SplineIndex() { }

	public EmbeddedSplineDataType get_Type() { }

	public SplineData<float4> GetOrCreateFloat4Data() { }

	public SplineData<Single> GetOrCreateFloatData() { }

	public SplineData<Int32> GetOrCreateIntData() { }

	public SplineData<Object> GetOrCreateObjectData() { }

	public void set_Container(SplineContainer value) { }

	public void set_Key(string value) { }

	public void set_SplineIndex(int value) { }

	public void set_Type(EmbeddedSplineDataType value) { }

	public bool TryGetFloat4Data(out SplineData<float4>& data) { }

	public bool TryGetFloatData(out SplineData<Single>& data) { }

	public bool TryGetIntData(out SplineData<Int32>& data) { }

	public bool TryGetObjectData(out SplineData<Object>& data) { }

	public bool TryGetSpline(out Spline spline) { }

}

