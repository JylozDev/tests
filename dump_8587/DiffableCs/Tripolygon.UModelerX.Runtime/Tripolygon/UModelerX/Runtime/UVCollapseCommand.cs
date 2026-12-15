namespace Tripolygon.UModelerX.Runtime;

public class UVCollapseCommand : UVEditorCompositeCommand
{
	[SerializeField]
	internal UVMoveTarget MergeType; //Field offset: 0x60
	[SerializeField]
	internal Int32[] UVIDs; //Field offset: 0x68

	private UVCollapseCommand() { }

	public UVCollapseCommand(UModelerXEditableMesh modelerMesh, List<Int32> inUVIDs, UVMoveTarget inMergeType) { }

	protected virtual void ExecuteCommandsImpl() { }

}

