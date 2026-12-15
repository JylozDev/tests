namespace Game.Global.SettingsDialog;

[IsReadOnly]
public struct InputActionBindingPair
{
	public readonly InputAction Action; //Field offset: 0x0
	public readonly int BinderIndex1; //Field offset: 0x8
	public readonly int BinderIndex2; //Field offset: 0xC
	public readonly CompositeButtonView DeleteButton; //Field offset: 0x10

	public bool AreBindingsEmpty
	{
		 get { } //Length: 413
	}

	public InputActionBindingPair(ControlBindingRow controlBindingRow, CompositeButtonView deleteButton) { }

	public bool get_AreBindingsEmpty() { }

	public void NullifyBindings() { }

}

