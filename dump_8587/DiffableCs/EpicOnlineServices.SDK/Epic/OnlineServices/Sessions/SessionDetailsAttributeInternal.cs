namespace Epic.OnlineServices.Sessions;

internal struct SessionDetailsAttributeInternal : IGettable<SessionDetailsAttribute>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Data; //Field offset: 0x8
	private SessionAttributeAdvertisementType m_AdvertisementType; //Field offset: 0x10

	public override void Get(out SessionDetailsAttribute other) { }

}

