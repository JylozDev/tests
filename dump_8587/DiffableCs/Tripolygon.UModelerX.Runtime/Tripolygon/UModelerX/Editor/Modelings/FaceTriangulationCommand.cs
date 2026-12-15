namespace Tripolygon.UModelerX.Editor.Modelings;

public abstract class FaceTriangulationCommand : ExtraPoolCommand<EdFaceTriangulationHintPool, EdFaceTriangulationHint>
{
	[SerializeField]
	public Int32[] FaceIDs; //Field offset: 0x88

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	protected virtual Int32[] KeyIDs
	{
		 get { } //Length: 8
	}

	protected FaceTriangulationCommand() { }

	public virtual void BackupData() { }

	public virtual EdBuildHint get_BuildHint() { }

	protected virtual Int32[] get_KeyIDs() { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	protected void UpdateHint() { }

}

