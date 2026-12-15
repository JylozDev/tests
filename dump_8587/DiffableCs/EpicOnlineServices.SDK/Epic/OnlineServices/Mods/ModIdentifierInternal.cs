namespace Epic.OnlineServices.Mods;

internal struct ModIdentifierInternal : IGettable<ModIdentifier>, ISettable<ModIdentifier>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_NamespaceId; //Field offset: 0x8
	private IntPtr m_ItemId; //Field offset: 0x10
	private IntPtr m_ArtifactId; //Field offset: 0x18
	private IntPtr m_Title; //Field offset: 0x20
	private IntPtr m_Version; //Field offset: 0x28

	public override void Dispose() { }

	public override void Get(out ModIdentifier other) { }

	public override void Set(ref ModIdentifier other) { }

}

