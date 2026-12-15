namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogGameRoundStartOptionsInternal : ISettable<LogGameRoundStartOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_SessionIdentifier; //Field offset: 0x8
	private IntPtr m_LevelName; //Field offset: 0x10
	private IntPtr m_ModeName; //Field offset: 0x18
	private uint m_RoundTimeSeconds; //Field offset: 0x20
	private AntiCheatCommonGameRoundCompetitionType m_CompetitionType; //Field offset: 0x24

	public override void Dispose() { }

	public override void Set(ref LogGameRoundStartOptions other) { }

}

