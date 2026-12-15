namespace Epic.OnlineServices.Achievements;

internal struct GetPlayerAchievementCountOptionsInternal : ISettable<GetPlayerAchievementCountOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref GetPlayerAchievementCountOptions other) { }

}

