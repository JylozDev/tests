namespace Game.Battle.EntityModel.BattleCharacter.Weapon;

public class CharacterRenderersVisibleViewUpdater : IUpdater
{
	private readonly CharacterClientModel _client; //Field offset: 0x10
	private readonly RendersVisibleView _view; //Field offset: 0x18
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x20
	private Mode _state; //Field offset: 0x28

	public CharacterRenderersVisibleViewUpdater(CharacterClientModel client, RendersVisibleView view, IBattleCharacterStateModel stateModel) { }

	public override void Update() { }

}

