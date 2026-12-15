namespace UnityEngine.Analytics;

[Flags]
public enum SendEventOptions : int
{
	kAppendNone = 0,
	kAppendBuildGuid = 1,
	kAppendBuildTarget = 2,
}

