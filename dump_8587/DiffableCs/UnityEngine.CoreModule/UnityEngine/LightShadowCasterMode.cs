namespace UnityEngine;

[NativeHeader("Runtime/Camera/SharedLightData.h")]
public enum LightShadowCasterMode : int
{
	Default = 0,
	NonLightmappedOnly = 1,
	Everything = 2,
}

