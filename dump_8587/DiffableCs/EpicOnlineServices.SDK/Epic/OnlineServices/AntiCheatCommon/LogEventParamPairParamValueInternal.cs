namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogEventParamPairParamValueInternal : ISettable<LogEventParamPairParamValue>, IDisposable
{
	private IntPtr m_ClientHandle; //Field offset: 0x0
	private IntPtr m_String; //Field offset: 0x0
	private uint m_UInt32; //Field offset: 0x0
	private int m_Int32; //Field offset: 0x0
	private ulong m_UInt64; //Field offset: 0x0
	private long m_Int64; //Field offset: 0x0
	private Vec3fInternal m_Vec3f; //Field offset: 0x0
	private QuatInternal m_Quat; //Field offset: 0x0
	private float m_Float; //Field offset: 0x0

	public override void Dispose() { }

	public override void Set(ref LogEventParamPairParamValue other) { }

}

