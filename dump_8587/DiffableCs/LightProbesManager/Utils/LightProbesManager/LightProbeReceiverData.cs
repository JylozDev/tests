namespace Utils.LightProbesManager;

public struct LightProbeReceiverData
{
	public OrientedBoundingBoxData OrientedBoundingBoxData; //Field offset: 0x0
	public float3 LastUpdatedPosition; //Field offset: 0x28
	public float3 AnchorPositionLocal; //Field offset: 0x34
	public float IntersectionFactor; //Field offset: 0x40
	public int CurrentTetrahedronIndex; //Field offset: 0x44

	public LightProbeReceiverData(LightProbeReceiver lightProbeReceiver) { }

	public static float3 CalculateAnchorPositionLocal(LightProbeReceiver lightProbeReceiver, OrientedBoundingBoxData orientedBoundingBoxData) { }

	public void ResetUpdateState() { }

}

