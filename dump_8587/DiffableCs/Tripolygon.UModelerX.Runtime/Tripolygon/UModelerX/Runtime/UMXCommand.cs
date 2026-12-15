namespace Tripolygon.UModelerX.Runtime;

public abstract class UMXCommand : ICommand, ISerializationCallbackReceiver
{
	[SerializeField]
	private string name; //Field offset: 0x10
	[SerializeField]
	private bool IsUndo; //Field offset: 0x18
	[CompilerGenerated]
	private EventHandler Executed; //Field offset: 0x20
	[CompilerGenerated]
	private EventHandler Undone; //Field offset: 0x28

	public event EventHandler Executed
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler Undone
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	[Browsable(False)]
	[ReadOnly(True)]
	public string Name
	{
		 get { } //Length: 5
		 set { } //Length: 118
	}

	private override bool Tripolygon.UModelerX.Runtime.ICommand.IsUndo
	{
		private get { } //Length: 5
		private set { } //Length: 4
	}

	protected UMXCommand() { }

	[CompilerGenerated]
	public void add_Executed(EventHandler value) { }

	[CompilerGenerated]
	public void add_Undone(EventHandler value) { }

	private void Execute(UMXCommandContext commandContext) { }

	public string get_Name() { }

	protected override void OnAfterDeserialize() { }

	protected override void OnBeforeSerialize() { }

	protected abstract void OnExecute(UMXCommandContext commandContext) { }

	protected override void OnExecuted(EventArgs e) { }

	protected override void OnPostExecute(UMXCommandContext commandContext) { }

	internal override void OnPostUndo() { }

	protected override void OnPreExecute() { }

	protected override void OnPreUndo() { }

	protected override bool OnRedo(UMXCommandContext commandContext) { }

	protected abstract void OnUndo(UMXCommandContext commandContext) { }

	protected override void OnUndone(EventArgs e) { }

	protected override void OnValidate() { }

	[CompilerGenerated]
	public void remove_Executed(EventHandler value) { }

	[CompilerGenerated]
	public void remove_Undone(EventHandler value) { }

	public void set_Name(string value) { }

	public virtual string ToString() { }

	private override void Tripolygon.UModelerX.Runtime.ICommand.Execute(UMXCommandContext commandContext) { }

	private override bool Tripolygon.UModelerX.Runtime.ICommand.get_IsUndo() { }

	private override void Tripolygon.UModelerX.Runtime.ICommand.set_IsUndo(bool value) { }

	private override void Tripolygon.UModelerX.Runtime.ICommand.Undo(UMXCommandContext commandContext) { }

	private void Undo(UMXCommandContext commandContext) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	private void Validate() { }

}

