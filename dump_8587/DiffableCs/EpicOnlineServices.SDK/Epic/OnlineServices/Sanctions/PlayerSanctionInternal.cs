namespace Epic.OnlineServices.Sanctions;

internal struct PlayerSanctionInternal : IGettable<PlayerSanction>
{
	private int m_ApiVersion; //Field offset: 0x0
	private long m_TimePlaced; //Field offset: 0x8
	private IntPtr m_Action; //Field offset: 0x10
	private long m_TimeExpires; //Field offset: 0x18
	private IntPtr m_ReferenceId; //Field offset: 0x20

	public override void Get(out PlayerSanction other) { }

}

