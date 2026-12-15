namespace Tripolygon.UModelerX.Runtime.Commands;

public sealed class MoveModifierCommand : UMXModifierCommandBase
{
	[CompilerGenerated]
	[SerializeReference]
	private UMXModifier <Modifier>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private int <NewIndex>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private int <OldIndex>k__BackingField; //Field offset: 0x64

	[ValidationNotNull]
	public UMXModifier Modifier
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int NewIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private int OldIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public MoveModifierCommand() { }

	[CompilerGenerated]
	public UMXModifier get_Modifier() { }

	[CompilerGenerated]
	public int get_NewIndex() { }

	[CompilerGenerated]
	public int get_OldIndex() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_Modifier(UMXModifier value) { }

	[CompilerGenerated]
	public void set_NewIndex(int value) { }

	[CompilerGenerated]
	private void set_OldIndex(int value) { }

}

