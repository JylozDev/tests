namespace Tripolygon.UModelerX.Runtime.Commands;

public sealed class RemoveModifierCommand : UMXModifierCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private int <OldCurrentIndex>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private int <OldIndex>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[SerializeReference]
	private UMXModifier <Modifier>k__BackingField; //Field offset: 0x60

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

	public private int OldCurrentIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int OldIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public RemoveModifierCommand() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public UMXModifier get_Modifier() { }

	[CompilerGenerated]
	public int get_OldCurrentIndex() { }

	[CompilerGenerated]
	public int get_OldIndex() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_Modifier(UMXModifier value) { }

	[CompilerGenerated]
	private void set_OldCurrentIndex(int value) { }

	[CompilerGenerated]
	private void set_OldIndex(int value) { }

}

