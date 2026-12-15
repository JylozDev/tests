namespace System.Net;

internal enum ReadState : int
{
	None = 0,
	Status = 1,
	Headers = 2,
	Content = 3,
	Aborted = 4,
}

