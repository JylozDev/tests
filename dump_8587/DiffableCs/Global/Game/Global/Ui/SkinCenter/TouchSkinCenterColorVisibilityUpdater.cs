namespace Game.Global.UI.SkinCenter;

public class TouchSkinCenterColorVisibilityUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"primaryColorContainer", "secondaryColorContainer", "tertiaryColorContainer", "toggleColorButton", "primaryColorButton", "secondaryColorButton", "thirdColorButton"})]
	private readonly ValueTuple<SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, SkinCenterSingleTabView, SkinCenterSingleTabView, SkinCenterSingleTabView, SkinCenterSingleTabView> _dialogView; //Field offset: 0x20
	private readonly CustomizerViewDescription _customizerViewDescription; //Field offset: 0x58

	public TouchSkinCenterColorVisibilityUpdater(SkinCenterDialogModel dialogModel, ValueTuple<SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, SkinCenterSingleTabView, SkinCenterSingleTabView, SkinCenterSingleTabView, SkinCenterSingleTabView> dialogView, CustomizerViewDescription customizerViewDescription) { }

	public override void Update() { }

}

