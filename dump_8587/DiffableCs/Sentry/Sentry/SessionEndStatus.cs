namespace Sentry;

public enum SessionEndStatus : int
{
	Exited = 0,
	Unhandled = 1,
	Crashed = 2,
	Abnormal = 3,
}

