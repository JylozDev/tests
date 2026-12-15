namespace Tripolygon.UModelerX.Runtime;

public class ColorBrushCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	[CompilerGenerated]
	private Dictionary<Int32, Color> <VertexIDs>k__BackingField; //Field offset: 0x68

	private Dictionary<Int32, Color> VertexIDs
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ColorBrushCommand() { }

	public void Assign(IEnumerable<Int32> inNewVerticesID, Color inNewVerticesColor) { }

	public void Assign(IEnumerable<Int32> inNewVerticesID, IEnumerable<Color> inNewVerticesColor) { }

	[CompilerGenerated]
	private Dictionary<Int32, Color> get_VertexIDs() { }

	[CompilerGenerated]
	private void set_VertexIDs(Dictionary<Int32, Color> value) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

	private void UpdateColor() { }

}

