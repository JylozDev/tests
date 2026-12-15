namespace Epic.OnlineServices.Achievements;

internal struct StatThresholdsInternal : IGettable<StatThresholds>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Name; //Field offset: 0x8
	private int m_Threshold; //Field offset: 0x10

	public override void Get(out StatThresholds other) { }

}

