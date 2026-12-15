namespace Tripolygon.UModelerX.Runtime;

public interface IBrushMethods
{

	public bool IsBackfaceSelect
	{
		 get { } //Length: 0
	}

	public void BrushEnd() { }

	public void BrushStart() { }

	public bool get_IsBackfaceSelect() { }

	public BrushData GetBrushData() { }

	public void RefreshBrushVertices(Dictionary<Int32, Single> newVertices) { }

	public void StartModify(int vertexID) { }

}

