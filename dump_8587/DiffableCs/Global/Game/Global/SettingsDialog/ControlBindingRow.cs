namespace Game.Global.SettingsDialog;

public class ControlBindingRow
{
	public readonly LocalizedString Name; //Field offset: 0x10
	public readonly InputAction Action; //Field offset: 0x18
	public readonly int PrimaryIndex; //Field offset: 0x20
	public readonly int SecondaryIndex; //Field offset: 0x24
	public readonly short Category; //Field offset: 0x28
	public readonly bool IsHold; //Field offset: 0x2A
	public readonly bool IsMouseScrollBind; //Field offset: 0x2B

	public ControlBindingRow(LocalizedString name, InputAction action, int primaryIndex, int secondaryIndex, short category, bool isHold, bool isMouseScrollBind) { }

}

