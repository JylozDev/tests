namespace Tripolygon.UModelerX.Runtime;

public class CollectFollowQuads
{
	private readonly EdMesh edMesh; //Field offset: 0x10
	private readonly int startFaceID; //Field offset: 0x18
	private readonly int uvChannel; //Field offset: 0x1C
	private List<HashSet`1<Int32>> collectedFaceIDs; //Field offset: 0x20

	public List<HashSet`1<Int32>> CollectedFaceIDs
	{
		 get { } //Length: 5
	}

	public CollectFollowQuads(EdMesh inEdMesh, int inFaceID, int uvChannel) { }

	public void AlignQuad() { }

	public void AlignQuadUnwrap() { }

	public void Collect(IEnumerable<Int32> selectedFaces, bool isUnwrapped) { }

	private HashSet<Int32> CollectQuad(int inFaceID, ref HashSet<Int32>& alreadyCollected, ref HashSet<Int32>& nextFaces) { }

	private HashSet<Int32> CollectUnwrapQuad(int inFaceID, ref HashSet<Int32>& alreadyCollected, ref HashSet<Int32>& nextFaces) { }

	public List<HashSet`1<Int32>> get_CollectedFaceIDs() { }

	public EdMesh GetEdMesh() { }

	private void Reset() { }

}

