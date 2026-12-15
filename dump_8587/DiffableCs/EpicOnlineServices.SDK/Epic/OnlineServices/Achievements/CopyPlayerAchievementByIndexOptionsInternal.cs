namespace Epic.OnlineServices.Achievements;

internal struct CopyPlayerAchievementByIndexOptionsInternal : ISettable<CopyPlayerAchievementByIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_TargetUserId; //Field offset: 0x8
	private uint m_AchievementIndex; //Field offset: 0x10
	private IntPtr m_LocalUserId; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref CopyPlayerAchievementByIndexOptions other) { }

}

