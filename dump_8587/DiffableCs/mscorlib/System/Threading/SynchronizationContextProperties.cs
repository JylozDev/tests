namespace System.Threading;

[Flags]
internal enum SynchronizationContextProperties : int
{
	None = 0,
	RequireWaitNotification = 1,
}

