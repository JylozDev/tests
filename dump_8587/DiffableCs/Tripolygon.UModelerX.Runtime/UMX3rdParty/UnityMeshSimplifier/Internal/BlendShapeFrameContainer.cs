namespace UMX3rdParty.UnityMeshSimplifier.Internal;

internal class BlendShapeFrameContainer
{
	private readonly float frameWeight; //Field offset: 0x10
	private readonly ResizableArray<Vector3> deltaVertices; //Field offset: 0x18
	private readonly ResizableArray<Vector3> deltaNormals; //Field offset: 0x20
	private readonly ResizableArray<Vector3> deltaTangents; //Field offset: 0x28

	public BlendShapeFrameContainer(BlendShapeFrame frame) { }

	public void InterpolateVertexAttributes(int dst, int i0, int i1, int i2, ref Vector3 barycentricCoord) { }

	public void MoveVertexElement(int dst, int src) { }

	public void Resize(int length, bool trimExess = false) { }

	public BlendShapeFrame ToBlendShapeFrame() { }

}

