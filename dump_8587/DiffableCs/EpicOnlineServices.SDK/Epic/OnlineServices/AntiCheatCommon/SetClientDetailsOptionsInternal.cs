namespace Epic.OnlineServices.AntiCheatCommon;

internal struct SetClientDetailsOptionsInternal : ISettable<SetClientDetailsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_ClientHandle; //Field offset: 0x8
	private AntiCheatCommonClientFlags m_ClientFlags; //Field offset: 0x10
	private AntiCheatCommonClientInput m_ClientInputMethod; //Field offset: 0x14

	public override void Dispose() { }

	public override void Set(ref SetClientDetailsOptions other) { }

}

