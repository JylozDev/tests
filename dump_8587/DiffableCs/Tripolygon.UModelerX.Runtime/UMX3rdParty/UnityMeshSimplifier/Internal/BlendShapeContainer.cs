namespace UMX3rdParty.UnityMeshSimplifier.Internal;

internal class BlendShapeContainer
{
	private readonly string shapeName; //Field offset: 0x10
	private readonly BlendShapeFrameContainer[] frames; //Field offset: 0x18

	public BlendShapeContainer(BlendShape blendShape) { }

	public void InterpolateVertexAttributes(int dst, int i0, int i1, int i2, ref Vector3 barycentricCoord) { }

	public void MoveVertexElement(int dst, int src) { }

	public void Resize(int length, bool trimExess = false) { }

	public BlendShape ToBlendShape() { }

}

