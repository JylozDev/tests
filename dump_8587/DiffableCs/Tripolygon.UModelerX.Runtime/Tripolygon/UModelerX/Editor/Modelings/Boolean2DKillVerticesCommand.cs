namespace Tripolygon.UModelerX.Editor.Modelings;

public class Boolean2DKillVerticesCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public EdVertexPool vertexPool; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf>b__0(int a) { }

	}

	private List<Int32> vertexList; //Field offset: 0x68
	private List<Int32> uvList; //Field offset: 0x70
	[SerializeReference]
	public Boolean2DCommand boolean2DCommand; //Field offset: 0x78

	public Boolean2DKillVerticesCommand() { }

	public void Assign(Boolean2DCommand boolean2DCommand) { }

	protected virtual void SetShelfStageClear(ShelfStage inShelfStage) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

}

