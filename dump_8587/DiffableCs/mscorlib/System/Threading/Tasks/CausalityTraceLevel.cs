namespace System.Threading.Tasks;

[FriendAccessAllowed]
internal enum CausalityTraceLevel : int
{
	Required = 0,
	Important = 1,
	Verbose = 2,
}

