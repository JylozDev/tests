namespace System.Net;

[Flags]
internal enum CloseExState : int
{
	Normal = 0,
	Abort = 1,
	Silent = 2,
}

