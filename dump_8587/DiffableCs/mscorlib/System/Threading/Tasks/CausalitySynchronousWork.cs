namespace System.Threading.Tasks;

internal enum CausalitySynchronousWork : int
{
	CompletionNotification = 0,
	ProgressNotification = 1,
	Execution = 2,
}

