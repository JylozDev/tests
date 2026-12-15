namespace DevToDev.Core.Internal.Backends;

internal enum HostSwitchResultKind : int
{
	Switched = 0,
	AlreadySwitched = 1,
	Exhausted = 2,
}

