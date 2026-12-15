namespace Epic.OnlineServices.Lobby;

internal struct AttributeInternal : IGettable<Attribute>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Data; //Field offset: 0x8
	private LobbyAttributeVisibility m_Visibility; //Field offset: 0x10

	public override void Get(out Attribute other) { }

}

