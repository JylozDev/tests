namespace Tripolygon.UModelerX.Runtime.Commands;

public sealed class SelectModifierCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private UMXModifier <NewModifier>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private UMXModifier <OldModifier>k__BackingField; //Field offset: 0x60

	public virtual UMXCommandModificationType ModificationType
	{
		 get { } //Length: 3
	}

	public UMXModifier NewModifier
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private UMXModifier OldModifier
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SelectModifierCommand() { }

	public virtual UMXCommandModificationType get_ModificationType() { }

	[CompilerGenerated]
	public UMXModifier get_NewModifier() { }

	[CompilerGenerated]
	public UMXModifier get_OldModifier() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_NewModifier(UMXModifier value) { }

	[CompilerGenerated]
	private void set_OldModifier(UMXModifier value) { }

}

