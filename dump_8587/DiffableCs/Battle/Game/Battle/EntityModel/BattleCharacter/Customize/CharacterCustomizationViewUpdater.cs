namespace Game.Battle.EntityModel.BattleCharacter.Customize;

public class CharacterCustomizationViewUpdater : IUpdater
{
	private readonly IUpdater _modelUpdater; //Field offset: 0x10
	private readonly IUpdater _viewUpdater; //Field offset: 0x18
	private readonly IUpdater _constrictViewUpdater; //Field offset: 0x20

	public CharacterCustomizationViewUpdater(CharacterClientModel characterClientModel, CharacterCustomizationView customizationView, CustomizerViewDescription customizerViewDescription, ICustomizationModel customizationModel, ICustomizationVersionModel versionModel, ScopesLoadingModel scopesLoadingModel, IRegisterDisposable disposable) { }

	public override void Update() { }

}

