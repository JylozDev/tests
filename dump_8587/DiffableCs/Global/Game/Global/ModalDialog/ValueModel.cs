namespace Game.Global.ModalDialog;

public class ValueModel
{
	public bool IsValid; //Field offset: 0x10
	public bool HasTip; //Field offset: 0x11
	public bool IsFocused; //Field offset: 0x12
	public string Value; //Field offset: 0x18
	public IText FinalError; //Field offset: 0x20

	public ValueModel() { }

	public void Clear() { }

}

