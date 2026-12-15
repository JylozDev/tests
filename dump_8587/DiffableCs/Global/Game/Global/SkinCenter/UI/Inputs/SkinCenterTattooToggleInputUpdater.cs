namespace Game.Global.SkinCenter.UI.Inputs;

public class SkinCenterTattooToggleInputUpdater : IUpdater
{
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	private readonly ToggleStateView _toggleView; //Field offset: 0x20
	private readonly Action<Boolean> _toggleAction; //Field offset: 0x28
	private bool _value; //Field offset: 0x30

	public SkinCenterTattooToggleInputUpdater(GlobalUISoundModel soundModel, SkinCenterDialogModel dialogModel, ToggleStateView toggleView, Action<Boolean> toggleAction) { }

	public override void Update() { }

}

