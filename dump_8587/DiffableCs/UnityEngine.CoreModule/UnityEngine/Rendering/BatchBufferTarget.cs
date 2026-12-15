namespace UnityEngine.Rendering;

public enum BatchBufferTarget : int
{
	Unknown = 0,
	UnsupportedByUnderlyingGraphicsApi = -1,
	RawBuffer = 1,
	ConstantBuffer = 2,
}

