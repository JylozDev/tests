namespace Epic.OnlineServices.Mods;

internal struct ModInfoInternal : IGettable<ModInfo>
{
	private int m_ApiVersion; //Field offset: 0x0
	private int m_ModsCount; //Field offset: 0x4
	private IntPtr m_Mods; //Field offset: 0x8
	private ModEnumerationType m_Type; //Field offset: 0x10

	public override void Get(out ModInfo other) { }

}

