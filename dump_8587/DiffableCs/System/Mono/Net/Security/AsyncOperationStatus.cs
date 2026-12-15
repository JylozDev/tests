namespace Mono.Net.Security;

internal enum AsyncOperationStatus : int
{
	Initialize = 0,
	Continue = 1,
	ReadDone = 2,
	Complete = 3,
}

