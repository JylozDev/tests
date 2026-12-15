namespace System.Runtime.ConstrainedExecution;

public enum Consistency : int
{
	MayCorruptProcess = 0,
	MayCorruptAppDomain = 1,
	MayCorruptInstance = 2,
	WillNotCorruptState = 3,
}

