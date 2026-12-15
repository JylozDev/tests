namespace Game.Global.SettingsDialog;

[IsReadOnly]
public struct ControlBindingSlot
{
	public readonly ControlBindingRow Row; //Field offset: 0x0
	public readonly int BinderIndex; //Field offset: 0x8

	public ControlBindingSlot(ControlBindingRow row, int binderIndex) { }

}

