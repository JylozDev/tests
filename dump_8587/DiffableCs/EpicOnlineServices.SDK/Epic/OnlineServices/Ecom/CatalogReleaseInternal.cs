namespace Epic.OnlineServices.Ecom;

internal struct CatalogReleaseInternal : IGettable<CatalogRelease>
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_CompatibleAppIdCount; //Field offset: 0x4
	private IntPtr m_CompatibleAppIds; //Field offset: 0x8
	private uint m_CompatiblePlatformCount; //Field offset: 0x10
	private IntPtr m_CompatiblePlatforms; //Field offset: 0x18
	private IntPtr m_ReleaseNote; //Field offset: 0x20

	public override void Get(out CatalogRelease other) { }

}

