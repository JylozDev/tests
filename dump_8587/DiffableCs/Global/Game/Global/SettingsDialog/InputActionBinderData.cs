namespace Game.Global.SettingsDialog;

[IsReadOnly]
public struct InputActionBinderData
{
	public readonly ControlActionBinderButton view; //Field offset: 0x0
	public readonly short category; //Field offset: 0x8
	public readonly InputAction action; //Field offset: 0x10
	public readonly int binderIndex; //Field offset: 0x18
	public readonly bool isHold; //Field offset: 0x1C
	public readonly bool isMouseScrollBind; //Field offset: 0x1D

	public InputActionBinderData(ControlActionBinderButton view, short category, InputAction action, int binderIndex, bool isHold = false, bool isMouseScrollBind = true) { }

}

