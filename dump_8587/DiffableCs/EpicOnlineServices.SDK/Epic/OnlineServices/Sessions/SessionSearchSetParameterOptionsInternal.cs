namespace Epic.OnlineServices.Sessions;

internal struct SessionSearchSetParameterOptionsInternal : ISettable<SessionSearchSetParameterOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Parameter; //Field offset: 0x8
	private ComparisonOp m_ComparisonOp; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref SessionSearchSetParameterOptions other) { }

}

