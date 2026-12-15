namespace CommunityToolkit.HighPerformance;

public static class SpinLockExtensions
{
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[IsByRefLike]
	[IsReadOnly]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	internal struct UnsafeLock
	{
		private readonly SpinLock* spinLock; //Field offset: 0x0
		private readonly bool lockTaken; //Field offset: 0x8

		internal UnsafeLock(SpinLock* spinLock) { }

		public void Dispose() { }

	}


	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Use SpinLockExtensions.Enter(ref SpinLock) instead.")]
	public static UnsafeLock Enter(SpinLock* spinLock) { }

}

