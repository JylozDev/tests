namespace Tripolygon.UModelerX.Runtime;

public class FaceHoleUVIter : FaceHoleElemIter
{
	protected readonly int UVChannel; //Field offset: 0x28

	public FaceHoleUVIter(EdMesh inEdMesh, int inFaceHoleID, int uvChannel) { }

	protected virtual int GetCurrentElem() { }

}

