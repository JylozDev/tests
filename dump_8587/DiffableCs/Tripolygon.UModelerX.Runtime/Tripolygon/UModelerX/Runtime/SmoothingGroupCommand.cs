namespace Tripolygon.UModelerX.Runtime;

public abstract class SmoothingGroupCommand : ElemSelectionCommand
{
	[SerializeField]
	protected Int32[] originalFaceIDs; //Field offset: 0xD8
	[SerializeField]
	protected Int32[] originalFaceSmoothingMasks; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private int <SmoothingGroupMask>k__BackingField; //Field offset: 0xE8

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public virtual UMXCommandModificationType ModificationType
	{
		 get { } //Length: 19
	}

	public int SmoothingGroupMask
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public SmoothingGroupCommand() { }

	public SmoothingGroupCommand(RenderableElemIDs inDeselectedElems, int mask) { }

	[CompilerGenerated]
	private int <StoreSmoothingGroup>b__6_0(int a) { }

	public virtual EdBuildHint get_BuildHint() { }

	public virtual UMXCommandModificationType get_ModificationType() { }

	[CompilerGenerated]
	public int get_SmoothingGroupMask() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	private void RevertSmoothingMask() { }

	[CompilerGenerated]
	public void set_SmoothingGroupMask(int value) { }

	protected abstract void SetSmoothingMask() { }

	protected void StoreSmoothingGroup() { }

}

