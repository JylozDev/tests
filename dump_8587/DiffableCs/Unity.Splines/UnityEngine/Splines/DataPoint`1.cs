namespace UnityEngine.Splines;

public struct DataPoint : IComparable<DataPoint`1<TDataType>>, IComparable<Single>, IDataPoint
{
	[FormerlySerializedAs("m_Time")]
	[SerializeField]
	private float m_Index; //Field offset: 0x0
	[SerializeField]
	private TDataType m_Value; //Field offset: 0x0

	public override float Index
	{
		 get { } //Length: 523
		 set { } //Length: 5
	}

	public TDataType Value
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public DataPoint`1(float index, TDataType value) { }

	public override int CompareTo(DataPoint<TDataType> other) { }

	public override int CompareTo(float other) { }

	public override float get_Index() { }

	public TDataType get_Value() { }

	public override void set_Index(float value) { }

	public void set_Value(TDataType value) { }

	public virtual string ToString() { }

}

