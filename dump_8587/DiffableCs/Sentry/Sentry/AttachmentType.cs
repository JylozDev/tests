namespace Sentry;

public enum AttachmentType : int
{
	Default = 0,
	Minidump = 1,
	AppleCrashReport = 2,
	UnrealContext = 3,
	UnrealLogs = 4,
	ViewHierarchy = 5,
}

