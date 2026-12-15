namespace Epic.OnlineServices.Platform;

public enum ApplicationStatus : int
{
	BackgroundConstrained = 0,
	BackgroundUnconstrained = 1,
	BackgroundSuspended = 2,
	Foreground = 3,
}

