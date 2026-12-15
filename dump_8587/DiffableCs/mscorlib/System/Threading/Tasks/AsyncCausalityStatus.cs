namespace System.Threading.Tasks;

[FriendAccessAllowed]
internal enum AsyncCausalityStatus : int
{
	Started = 0,
	Completed = 1,
	Canceled = 2,
	Error = 3,
}

