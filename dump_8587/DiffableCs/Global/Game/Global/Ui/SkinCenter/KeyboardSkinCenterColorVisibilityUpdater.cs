namespace Game.Global.UI.SkinCenter;

public class KeyboardSkinCenterColorVisibilityUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"colorContainer", "primaryColorContainer", "secondaryColorContainer", "tertiaryColorContainer", "primaryColorTitle", "secondaryColorTitle", "tertiaryColorTitle"})]
	private readonly ValueTuple<SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, LocalizeStringEvent, LocalizeStringEvent, LocalizeStringEvent> _dialogView; //Field offset: 0x20
	private readonly CharacterColorTabViewDescriptions _characterColorTabViewDescriptions; //Field offset: 0x58
	private readonly CustomizerViewDescription _customizerViewDescription; //Field offset: 0x60

	public KeyboardSkinCenterColorVisibilityUpdater(SkinCenterDialogModel dialogModel, ValueTuple<SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, SkinCenterContainerView, LocalizeStringEvent, LocalizeStringEvent, LocalizeStringEvent> dialogView, CharacterColorTabViewDescriptions characterColorTabViewDescriptions, CustomizerViewDescription customizerViewDescription) { }

	private bool NeedShowPrimaryColor(CharacterTabDescription characterTab) { }

	private bool NeedShowSecondaryColor(CharacterTabDescription characterTab) { }

	public override void Update() { }

}

