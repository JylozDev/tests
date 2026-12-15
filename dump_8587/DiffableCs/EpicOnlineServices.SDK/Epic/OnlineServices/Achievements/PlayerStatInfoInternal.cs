namespace Epic.OnlineServices.Achievements;

internal struct PlayerStatInfoInternal : IGettable<PlayerStatInfo>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Name; //Field offset: 0x8
	private int m_CurrentValue; //Field offset: 0x10
	private int m_ThresholdValue; //Field offset: 0x14

	public override void Get(out PlayerStatInfo other) { }

}

