namespace Epic.OnlineServices.Auth;

[Flags]
public enum LoginFlags : ulong
{
	None = 0,
	NoUserInterface = 1,
	NoInternalRetry = 2,
}

