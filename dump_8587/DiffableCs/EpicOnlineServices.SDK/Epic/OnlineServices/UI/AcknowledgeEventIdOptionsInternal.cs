namespace Epic.OnlineServices.UI;

internal struct AcknowledgeEventIdOptionsInternal : ISettable<AcknowledgeEventIdOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private ulong m_UiEventId; //Field offset: 0x8
	private Result m_Result; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref AcknowledgeEventIdOptions other) { }

}

