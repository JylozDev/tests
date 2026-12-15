namespace Epic.OnlineServices.Sessions;

internal struct SessionModificationAddAttributeOptionsInternal : ISettable<SessionModificationAddAttributeOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SessionAttribute; //Field offset: 0x8
	private SessionAttributeAdvertisementType m_AdvertisementType; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref SessionModificationAddAttributeOptions other) { }

}

