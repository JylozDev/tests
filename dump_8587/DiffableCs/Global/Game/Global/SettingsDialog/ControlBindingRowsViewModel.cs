namespace Game.Global.SettingsDialog;

public class ControlBindingRowsViewModel
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"view", "row"})]
	private readonly List<ValueTuple`2<ControlActionBinderView, ControlBindingRow>> _rows; //Field offset: 0x10
	[CompilerGenerated]
	private int <Version>k__BackingField; //Field offset: 0x18

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"view", "row"})]
	public IReadOnlyList<ValueTuple`2<ControlActionBinderView, ControlBindingRow>> Rows
	{
		 get { } //Length: 5
	}

	public private int Version
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public ControlBindingRowsViewModel() { }

	private int FindRow(ControlActionBinderView view) { }

	public IReadOnlyList<ValueTuple`2<ControlActionBinderView, ControlBindingRow>> get_Rows() { }

	[CompilerGenerated]
	public int get_Version() { }

	public void RemoveRow(ControlActionBinderView view) { }

	[CompilerGenerated]
	private void set_Version(int value) { }

	public void SetRow(ControlActionBinderView view, ControlBindingRow row) { }

}

