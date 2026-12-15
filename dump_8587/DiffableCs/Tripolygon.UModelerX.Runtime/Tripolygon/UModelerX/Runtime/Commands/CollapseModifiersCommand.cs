namespace Tripolygon.UModelerX.Runtime.Commands;

public sealed class CollapseModifiersCommand : UMXModifierCommandBase
{
	[SerializeReference]
	private UMXModifier[] oldModifiers; //Field offset: 0x58
	[SerializeField]
	private Int32[] oldModifiersIndices; //Field offset: 0x60
	[SerializeField]
	private int oldCurrentIndex; //Field offset: 0x68
	[SerializeField]
	public EdMesh oldMesh; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeReference]
	private UMXModifier <Modifier>k__BackingField; //Field offset: 0x78

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	[ValidationNotNull]
	public UMXModifier Modifier
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CollapseModifiersCommand() { }

	private static EdMesh CloneMesh(UModelerXEditableMesh modelerMesh) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public UMXModifier get_Modifier() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_Modifier(UMXModifier value) { }

}

