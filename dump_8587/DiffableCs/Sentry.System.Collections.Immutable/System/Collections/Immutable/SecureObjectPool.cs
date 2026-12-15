namespace System.Collections.Immutable;

internal class SecureObjectPool
{
	private static int s_poolUserIdCounter; //Field offset: 0x0
	internal const int UnassignedId = -1; //Field offset: 0x0

	public SecureObjectPool() { }

	internal static int NewId() { }

}

