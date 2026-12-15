namespace UnityEngine.Rendering.RadeonRays;

internal struct TopLevelAccelStruct : IDisposable
{
	public const Target topLevelBvhTarget = 16; //Field offset: 0x0
	public const Target instanceInfoTarget = 16; //Field offset: 0x0
	public GraphicsBuffer topLevelBvh; //Field offset: 0x0
	public GraphicsBuffer bottomLevelBvhs; //Field offset: 0x8
	public GraphicsBuffer instanceInfos; //Field offset: 0x10
	public uint instanceCount; //Field offset: 0x18

	public override void Dispose() { }

}

