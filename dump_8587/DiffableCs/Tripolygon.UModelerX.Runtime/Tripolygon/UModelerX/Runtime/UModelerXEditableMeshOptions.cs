namespace Tripolygon.UModelerX.Runtime;

public struct UModelerXEditableMeshOptions
{
	public static int OptionCount; //Field offset: 0x0
	public bool RecalculateTangents; //Field offset: 0x0
	public bool SaveInSceneFolder; //Field offset: 0x1
	public bool ColliderMode; //Field offset: 0x2
	public byte AutoHotspotChannel; //Field offset: 0x3
	public int AutoGenerateSmoothNormalToUVChannel; //Field offset: 0x4
	public byte AutoGenerateSmoothNormalVectorType; //Field offset: 0x8
	public float angleError; //Field offset: 0xC
	public float areaError; //Field offset: 0x10
	public float hardAngle; //Field offset: 0x14
	public float packMargin; //Field offset: 0x18

	private static UModelerXEditableMeshOptions() { }

	public int GetAutoGenerateSmoothNormalUVChannel() { }

	public bool IsAutoGenerateSmoothNormalToUVChannelEnabled(int uvChannel) { }

	public void SetAutoGenerateSmoothNormalToUVChannelEnabled(int uvChannel, bool enabled) { }

}

