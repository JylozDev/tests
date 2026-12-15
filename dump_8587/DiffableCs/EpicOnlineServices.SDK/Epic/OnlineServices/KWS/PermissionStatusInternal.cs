namespace Epic.OnlineServices.KWS;

internal struct PermissionStatusInternal : IGettable<PermissionStatus>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Name; //Field offset: 0x8
	private KWSPermissionStatus m_Status; //Field offset: 0x10

	public override void Get(out PermissionStatus other) { }

}

