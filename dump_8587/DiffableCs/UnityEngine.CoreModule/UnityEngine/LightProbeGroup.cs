namespace UnityEngine;

[NativeHeader("Runtime/Graphics/LightProbeGroup.h")]
public sealed class LightProbeGroup : Behaviour
{

	public Vector3[] probePositions
	{
		 get { } //Length: 5
	}

	public LightProbeGroup() { }

	public Vector3[] get_probePositions() { }

}

