namespace Epic.OnlineServices.Achievements;

internal struct QueryDefinitionsOptionsInternal : ISettable<QueryDefinitionsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_EpicUserId_DEPRECATED; //Field offset: 0x10
	private IntPtr m_HiddenAchievementIds_DEPRECATED; //Field offset: 0x18
	private uint m_HiddenAchievementsCount_DEPRECATED; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref QueryDefinitionsOptions other) { }

}

