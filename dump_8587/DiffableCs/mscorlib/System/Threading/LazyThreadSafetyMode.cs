namespace System.Threading;

public enum LazyThreadSafetyMode : int
{
	None = 0,
	PublicationOnly = 1,
	ExecutionAndPublication = 2,
}

