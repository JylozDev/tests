namespace System.Threading;

internal enum StackCrawlMark : int
{
	LookForMe = 0,
	LookForMyCaller = 1,
	LookForMyCallersCaller = 2,
	LookForThread = 3,
}

