namespace Models.Physics.Utils;

public struct ManifoldPointNative
{
	public float3 WorldPositionOnA; //Field offset: 0x0
	public float3 WorldPositionOnB; //Field offset: 0xC
	public float3 LocalPositionOnA; //Field offset: 0x18
	public float3 LocalPositionOnB; //Field offset: 0x24
	public float3 WorldNormalOnB; //Field offset: 0x30
	public float3 LocalNormalOnA; //Field offset: 0x3C
	public float3 LocalNormalOnB; //Field offset: 0x48
	public float Distance; //Field offset: 0x54
	public byte SurfaceTypeOnA; //Field offset: 0x58
	public byte SurfaceTypeOnB; //Field offset: 0x59

}

