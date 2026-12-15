namespace Epic.OnlineServices.Platform;

internal struct DesktopCrossplayStatusInfoInternal : IGettable<DesktopCrossplayStatusInfo>
{
	private DesktopCrossplayStatus m_Status; //Field offset: 0x0
	private int m_ServiceInitResult; //Field offset: 0x4

	public override void Get(out DesktopCrossplayStatusInfo other) { }

}

