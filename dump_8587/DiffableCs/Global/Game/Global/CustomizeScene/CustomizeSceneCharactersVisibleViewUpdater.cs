namespace Game.Global.CustomizeScene;

public class CustomizeSceneCharactersVisibleViewUpdater : IUpdater
{
	private readonly CharacterTemporaryModel _characterModel; //Field offset: 0x10
	private readonly ISexModel _sexModel; //Field offset: 0x18
	private readonly ICustomizationCharacterView _maleView; //Field offset: 0x20
	private readonly ICustomizationCharacterView _femaleView; //Field offset: 0x28
	private readonly ISkinLoadingModel _maleLoadingModel; //Field offset: 0x30
	private readonly ISkinLoadingModel _femaleLoadingModel; //Field offset: 0x38
	private Nullable<Boolean> _isActive; //Field offset: 0x40
	private Nullable<Boolean> _isMaleSelected; //Field offset: 0x42

	public CustomizeSceneCharactersVisibleViewUpdater(CharacterTemporaryModel characterModel, ISexModel sexModel, ICustomizationCharacterView maleView, ICustomizationCharacterView femaleView, ISkinLoadingModel maleLoadingModel, ISkinLoadingModel femaleLoadingModel) { }

	public override void Update() { }

}

