namespace Epic.OnlineServices.Achievements;

internal struct DefinitionInternal : IGettable<Definition>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_AchievementId; //Field offset: 0x8
	private IntPtr m_DisplayName; //Field offset: 0x10
	private IntPtr m_Description; //Field offset: 0x18
	private IntPtr m_LockedDisplayName; //Field offset: 0x20
	private IntPtr m_LockedDescription; //Field offset: 0x28
	private IntPtr m_HiddenDescription; //Field offset: 0x30
	private IntPtr m_CompletionDescription; //Field offset: 0x38
	private IntPtr m_UnlockedIconId; //Field offset: 0x40
	private IntPtr m_LockedIconId; //Field offset: 0x48
	private int m_IsHidden; //Field offset: 0x50
	private int m_StatThresholdsCount; //Field offset: 0x54
	private IntPtr m_StatThresholds; //Field offset: 0x58

	public override void Get(out Definition other) { }

}

