namespace Epic.OnlineServices.Presence;

internal struct InfoInternal : IGettable<Info>
{
	private int m_ApiVersion; //Field offset: 0x0
	private Status m_Status; //Field offset: 0x4
	private IntPtr m_UserId; //Field offset: 0x8
	private IntPtr m_ProductId; //Field offset: 0x10
	private IntPtr m_ProductVersion; //Field offset: 0x18
	private IntPtr m_Platform; //Field offset: 0x20
	private IntPtr m_RichText; //Field offset: 0x28
	private int m_RecordsCount; //Field offset: 0x30
	private IntPtr m_Records; //Field offset: 0x38
	private IntPtr m_ProductName; //Field offset: 0x40
	private IntPtr m_IntegratedPlatform; //Field offset: 0x48

	public override void Get(out Info other) { }

}

