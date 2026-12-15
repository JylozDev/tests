namespace Epic.OnlineServices.Sessions;

internal struct AttributeDataValueInternal : IGettable<AttributeDataValue, AttributeType>, ISettable<AttributeDataValue>, IDisposable
{
	private long m_AsInt64; //Field offset: 0x0
	private double m_AsDouble; //Field offset: 0x0
	private int m_AsBool; //Field offset: 0x0
	private IntPtr m_AsUtf8; //Field offset: 0x0

	public override void Dispose() { }

	public override void Get(out AttributeDataValue other, AttributeType enumValue, Nullable<Int32> arrayLength) { }

	public override void Set(ref AttributeDataValue other) { }

}

