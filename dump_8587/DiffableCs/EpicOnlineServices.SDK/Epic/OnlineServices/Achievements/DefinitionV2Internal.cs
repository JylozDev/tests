namespace Epic.OnlineServices.Achievements;

internal struct DefinitionV2Internal : IGettable<DefinitionV2>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_AchievementId; //Field offset: 0x8
	private IntPtr m_UnlockedDisplayName; //Field offset: 0x10
	private IntPtr m_UnlockedDescription; //Field offset: 0x18
	private IntPtr m_LockedDisplayName; //Field offset: 0x20
	private IntPtr m_LockedDescription; //Field offset: 0x28
	private IntPtr m_FlavorText; //Field offset: 0x30
	private IntPtr m_UnlockedIconURL; //Field offset: 0x38
	private IntPtr m_LockedIconURL; //Field offset: 0x40
	private int m_IsHidden; //Field offset: 0x48
	private uint m_StatThresholdsCount; //Field offset: 0x4C
	private IntPtr m_StatThresholds; //Field offset: 0x50

	public override void Get(out DefinitionV2 other) { }

}

