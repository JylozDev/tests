namespace Epic.OnlineServices.UI;

internal struct PrePresentOptionsInternal : ISettable<PrePresentOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_PlatformSpecificData; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref PrePresentOptions other) { }

}

