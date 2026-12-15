namespace Epic.OnlineServices.Reports;

internal struct SendPlayerBehaviorReportOptionsInternal : ISettable<SendPlayerBehaviorReportOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_ReporterUserId; //Field offset: 0x8
	private IntPtr m_ReportedUserId; //Field offset: 0x10
	private PlayerReportsCategory m_Category; //Field offset: 0x18
	private IntPtr m_Message; //Field offset: 0x20
	private IntPtr m_Context; //Field offset: 0x28

	public override void Dispose() { }

	public override void Set(ref SendPlayerBehaviorReportOptions other) { }

}

