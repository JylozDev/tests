namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogPlayerUseAbilityOptionsInternal : ISettable<LogPlayerUseAbilityOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_PlayerHandle; //Field offset: 0x8
	private uint m_AbilityId; //Field offset: 0x10
	private uint m_AbilityDurationMs; //Field offset: 0x14
	private uint m_AbilityCooldownMs; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref LogPlayerUseAbilityOptions other) { }

}

