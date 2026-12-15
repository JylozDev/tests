namespace Tripolygon.UModelerX.Runtime.Commands;

public sealed class InsertModifierCommand : UMXModelerCommandBase
{
	[SerializeField]
	private string modifierTypeName; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private int <NewIndex>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private int <OldIndex>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	[SerializeField]
	private string <ModifierName>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeReference]
	private UMXModifier <Modifier>k__BackingField; //Field offset: 0x70

	public private UMXModifier Modifier
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[ValidationString(AllowEmpty = False)]
	public string ModifierName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[ValidationNotNull]
	public Type ModifierType
	{
		 get { } //Length: 77
		 set { } //Length: 101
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

	public InsertModifierCommand() { }

	[CompilerGenerated]
	public UMXModifier get_Modifier() { }

	[CompilerGenerated]
	public string get_ModifierName() { }

	public Type get_ModifierType() { }

	[CompilerGenerated]
	public int get_NewIndex() { }

	[CompilerGenerated]
	public int get_OldIndex() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	private void set_Modifier(UMXModifier value) { }

	[CompilerGenerated]
	public void set_ModifierName(string value) { }

	public void set_ModifierType(Type value) { }

	[CompilerGenerated]
	public void set_NewIndex(int value) { }

	[CompilerGenerated]
	private void set_OldIndex(int value) { }

}

