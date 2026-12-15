namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogPlayerTakeDamageOptionsInternal : ISettable<LogPlayerTakeDamageOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_VictimPlayerHandle; //Field offset: 0x8
	private IntPtr m_VictimPlayerPosition; //Field offset: 0x10
	private IntPtr m_VictimPlayerViewRotation; //Field offset: 0x18
	private IntPtr m_AttackerPlayerHandle; //Field offset: 0x20
	private IntPtr m_AttackerPlayerPosition; //Field offset: 0x28
	private IntPtr m_AttackerPlayerViewRotation; //Field offset: 0x30
	private int m_IsHitscanAttack; //Field offset: 0x38
	private int m_HasLineOfSight; //Field offset: 0x3C
	private int m_IsCriticalHit; //Field offset: 0x40
	private uint m_HitBoneId_DEPRECATED; //Field offset: 0x44
	private float m_DamageTaken; //Field offset: 0x48
	private float m_HealthRemaining; //Field offset: 0x4C
	private AntiCheatCommonPlayerTakeDamageSource m_DamageSource; //Field offset: 0x50
	private AntiCheatCommonPlayerTakeDamageType m_DamageType; //Field offset: 0x54
	private AntiCheatCommonPlayerTakeDamageResult m_DamageResult; //Field offset: 0x58
	private IntPtr m_PlayerUseWeaponData; //Field offset: 0x60
	private uint m_TimeSincePlayerUseWeaponMs; //Field offset: 0x68
	private IntPtr m_DamagePosition; //Field offset: 0x70
	private IntPtr m_AttackerPlayerViewPosition; //Field offset: 0x78

	public override void Dispose() { }

	public override void Set(ref LogPlayerTakeDamageOptions other) { }

}

