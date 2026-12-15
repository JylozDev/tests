namespace Tripolygon.UModelerX.Runtime;

public class InheritFaceCommand : UMXCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private int <ParentFaceID>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private int <NewFaceID>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private InheritFaceOptions <Options>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private int <InheritedMatID>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private int <InheritedSmoothingGroup>k__BackingField; //Field offset: 0x74

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	private int InheritedMatID
	{
		[CompilerGenerated]
		private get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private int InheritedSmoothingGroup
	{
		[CompilerGenerated]
		private get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int NewFaceID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public InheritFaceOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int ParentFaceID
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public InheritFaceCommand(int parentFaceID, int newFaceID, InheritFaceOptions options = null) { }

	public InheritFaceCommand() { }

	private void ApplyFaceProperties() { }

	protected virtual void ExecuteCommandsImpl() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	private int get_InheritedMatID() { }

	[CompilerGenerated]
	private int get_InheritedSmoothingGroup() { }

	[CompilerGenerated]
	public int get_NewFaceID() { }

	[CompilerGenerated]
	public InheritFaceOptions get_Options() { }

	[CompilerGenerated]
	public int get_ParentFaceID() { }

	private void InheritFaceColor(EdMesh edMesh) { }

	private void InheritFaceTriangulationHint(EdMesh edMesh) { }

	private void InheritFaceUVParam(EdMesh edMesh) { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	private void set_InheritedMatID(int value) { }

	[CompilerGenerated]
	private void set_InheritedSmoothingGroup(int value) { }

	[CompilerGenerated]
	public void set_NewFaceID(int value) { }

	[CompilerGenerated]
	public void set_Options(InheritFaceOptions value) { }

	[CompilerGenerated]
	public void set_ParentFaceID(int value) { }

}

