namespace UnityEngine.Splines;

public struct SplineInfo : IEquatable<SplineInfo>, ISerializationCallbackReceiver
{
	[SerializeField]
	private object m_Object; //Field offset: 0x0
	[SerializeReference]
	private ISplineContainer m_Container; //Field offset: 0x8
	[SerializeField]
	private int m_SplineIndex; //Field offset: 0x10

	public ISplineContainer Container
	{
		 get { } //Length: 72
		 set { } //Length: 13
	}

	public int Index
	{
		 get { } //Length: 95
		 set { } //Length: 4
	}

	public float4x4 LocalToWorld
	{
		 get { } //Length: 381
	}

	public object Object
	{
		 get { } //Length: 4
	}

	public Spline Spline
	{
		 get { } //Length: 379
	}

	public Transform Transform
	{
		 get { } //Length: 109
	}

	public SplineInfo(ISplineContainer container, int index) { }

	public override bool Equals(SplineInfo other) { }

	public virtual bool Equals(object obj) { }

	public ISplineContainer get_Container() { }

	public int get_Index() { }

	public float4x4 get_LocalToWorld() { }

	public object get_Object() { }

	public Spline get_Spline() { }

	public Transform get_Transform() { }

	public virtual int GetHashCode() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void set_Container(ISplineContainer value) { }

	public void set_Index(int value) { }

}

