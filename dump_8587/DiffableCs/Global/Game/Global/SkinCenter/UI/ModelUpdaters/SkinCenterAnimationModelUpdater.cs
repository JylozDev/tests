namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterAnimationModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly CharacterTabViewDescriptions _customizeAnimationDescription; //Field offset: 0x18
	private readonly AnimationModel _animationModel; //Field offset: 0x20

	public SkinCenterAnimationModelUpdater(SkinCenterDialogModel dialogModel, CharacterTabViewDescriptions customizeAnimationDescription) { }

	public override void Update() { }

	private void UpdateByTab(SkinCenterTab tab) { }

}

