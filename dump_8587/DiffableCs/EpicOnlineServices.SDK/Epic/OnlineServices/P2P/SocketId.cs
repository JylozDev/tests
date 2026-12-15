namespace Epic.OnlineServices.P2P;

public struct SocketId
{
	public static readonly SocketId Empty; //Field offset: 0x0
	private const int MaxSocketNameLength = 32; //Field offset: 0x0
	private const int ApiVersionLength = 4; //Field offset: 0x0
	private const int NullTerminatorSpace = 1; //Field offset: 0x0
	private const int TotalSizeInBytes = 37; //Field offset: 0x0
	private bool m_CacheValid; //Field offset: 0x0
	private string m_CachedSocketName; //Field offset: 0x8
	internal Byte[] m_AllBytes; //Field offset: 0x10
	internal Byte[] m_SwapBuffer; //Field offset: 0x18

	public string SocketName
	{
		 get { } //Length: 98
		 set { } //Length: 292
	}

	private static SocketId() { }

	internal void CheckIfChanged(bool wasCacheValid) { }

	private void CopyIdToSwapBuffer() { }

	private void EnsureStorage() { }

	public string get_SocketName() { }

	internal bool PrepareForUpdate() { }

	private void RebuildStringFromBuffer() { }

	public void set_SocketName(string value) { }

}

