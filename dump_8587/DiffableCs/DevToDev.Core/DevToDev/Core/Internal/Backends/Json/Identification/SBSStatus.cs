namespace DevToDev.Core.Internal.Backends.Json.Identification;

internal enum SBSStatus : long
{
	None = 0,
	Expired = 1,
	Refunded = 2,
	Trial = 3,
	New = 4,
	Renewed = 5,
	Reactivated = 6,
	Upgraded = 7,
	Downgraded = 8,
}

