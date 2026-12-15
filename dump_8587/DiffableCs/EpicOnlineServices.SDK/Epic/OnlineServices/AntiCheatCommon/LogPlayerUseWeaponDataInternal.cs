namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogPlayerUseWeaponDataInternal : ISettable<LogPlayerUseWeaponData>, IDisposable
{
	private IntPtr m_PlayerHandle; //Field offset: 0x0
	private IntPtr m_PlayerPosition; //Field offset: 0x8
	private IntPtr m_PlayerViewRotation; //Field offset: 0x10
	private int m_IsPlayerViewZoomed; //Field offset: 0x18
	private int m_IsMeleeAttack; //Field offset: 0x1C
	private IntPtr m_WeaponName; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref LogPlayerUseWeaponData other) { }

}

