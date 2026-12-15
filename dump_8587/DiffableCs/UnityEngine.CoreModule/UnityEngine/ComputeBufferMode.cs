namespace UnityEngine;

[NativeType("Runtime/GfxDevice/GfxDeviceTypes.h")]
public enum ComputeBufferMode : int
{
	Immutable = 0,
	Dynamic = 1,
	Circular = 2,
	StreamOut = 3,
	SubUpdates = 4,
}

