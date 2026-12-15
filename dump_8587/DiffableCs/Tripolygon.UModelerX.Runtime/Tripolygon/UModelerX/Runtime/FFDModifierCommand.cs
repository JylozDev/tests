namespace Tripolygon.UModelerX.Runtime;

internal class FFDModifierCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private Properties <PropertiesAsExecution>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private EdMesh <CageMeshAsExecution>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private EdMesh <CageMeshAsUndo>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private FFDModifier <Modifier>k__BackingField; //Field offset: 0x88

	public private EdMesh CageMeshAsExecution
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EdMesh CageMeshAsUndo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[ValidationNotNull]
	public FFDModifier Modifier
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public private Properties PropertiesAsExecution
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 26
	}

	public FFDModifierCommand() { }

	[CompilerGenerated]
	public EdMesh get_CageMeshAsExecution() { }

	[CompilerGenerated]
	public EdMesh get_CageMeshAsUndo() { }

	[CompilerGenerated]
	public FFDModifier get_Modifier() { }

	[CompilerGenerated]
	public Properties get_PropertiesAsExecution() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	private void set_CageMeshAsExecution(EdMesh value) { }

	[CompilerGenerated]
	private void set_CageMeshAsUndo(EdMesh value) { }

	[CompilerGenerated]
	public void set_Modifier(FFDModifier value) { }

	[CompilerGenerated]
	private void set_PropertiesAsExecution(Properties value) { }

}

