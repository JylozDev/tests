namespace Utils.SoftwareOcclusionCulling.Debugger;

[BurstCompile]
public struct ConvertOcclusionBufferToTexture : IJob
{
	[ReadOnly]
	public float CameraFarClipPlane; //Field offset: 0x0
	[ReadOnly]
	public float CameraNearClipPlane; //Field offset: 0x4
	[ReadOnly]
	public NativeArray<Single> OcclusionBuffer; //Field offset: 0x8
	[WriteOnly]
	public NativeArray<Color32> Texture; //Field offset: 0x18

	public override void Execute() { }

}

