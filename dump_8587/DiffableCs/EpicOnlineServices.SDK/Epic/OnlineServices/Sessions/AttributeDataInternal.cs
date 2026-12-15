namespace Epic.OnlineServices.Sessions;

internal struct AttributeDataInternal : IGettable<AttributeData>, ISettable<AttributeData>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Key; //Field offset: 0x8
	private AttributeDataValueInternal m_Value; //Field offset: 0x10
	private AttributeType m_ValueType; //Field offset: 0x18

	public override void Dispose() { }

	public override void Get(out AttributeData other) { }

	public override void Set(ref AttributeData other) { }

}

