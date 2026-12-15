namespace System.Runtime.InteropServices;

public enum GCHandleType : int
{
	Weak = 0,
	WeakTrackResurrection = 1,
	Normal = 2,
	Pinned = 3,
}

