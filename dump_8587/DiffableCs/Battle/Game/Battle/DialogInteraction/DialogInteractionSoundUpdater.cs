namespace Game.Battle.DialogInteraction;

public class DialogInteractionSoundUpdater : IUpdater
{
	private readonly DialogInteractionSoundModel _soundModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly IReadOnlyDictionary<Int32, BattleCharacterEntityView> _characterEntityViews; //Field offset: 0x20
	private readonly BattleCharacterSexSoundEnumViewDescriptions _soundViewDescriptions; //Field offset: 0x28

	public DialogInteractionSoundUpdater(DialogInteractionSoundModel soundModel, IBattleEntitiesModel battleEntitiesModel, IReadOnlyDictionary<Int32, BattleCharacterEntityView> characterEntityViews, BattleCharacterSexSoundEnumViewDescriptions soundViewDescriptions) { }

	public override void Update() { }

}

