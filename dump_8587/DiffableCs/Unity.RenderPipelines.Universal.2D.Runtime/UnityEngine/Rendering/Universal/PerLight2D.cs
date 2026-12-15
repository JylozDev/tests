namespace UnityEngine.Rendering.Universal;

internal struct PerLight2D
{
	internal float4x4 InvMatrix; //Field offset: 0x0
	internal float4 Color; //Field offset: 0x40
	internal float4 Position; //Field offset: 0x50
	internal float FalloffIntensity; //Field offset: 0x60
	internal float FalloffDistance; //Field offset: 0x64
	internal float OuterAngle; //Field offset: 0x68
	internal float InnerAngle; //Field offset: 0x6C
	internal float InnerRadiusMult; //Field offset: 0x70
	internal float VolumeOpacity; //Field offset: 0x74
	internal float ShadowIntensity; //Field offset: 0x78
	internal int LightType; //Field offset: 0x7C

}

