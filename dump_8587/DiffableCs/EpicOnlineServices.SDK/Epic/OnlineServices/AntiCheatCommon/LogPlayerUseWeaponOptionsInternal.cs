namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogPlayerUseWeaponOptionsInternal : ISettable<LogPlayerUseWeaponOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UseWeaponData; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref LogPlayerUseWeaponOptions other) { }

}

