namespace Epic.OnlineServices.AntiCheatClient;

internal struct Reserved02OptionsInternal : ISettable<Reserved02Options>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private long m_Reserved1; //Field offset: 0x8
	private uint m_Reserved2; //Field offset: 0x10
	private uint m_Reserved3; //Field offset: 0x14
	private IntPtr m_Reserved4; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref Reserved02Options other) { }

}

