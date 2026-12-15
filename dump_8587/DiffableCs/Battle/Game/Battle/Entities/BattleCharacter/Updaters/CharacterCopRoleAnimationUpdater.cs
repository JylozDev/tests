namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterCopRoleAnimationUpdater : IUpdater
{
	private readonly IPrimitiveModel<PlayerRoleDescription> _characterModelRole; //Field offset: 0x10
	private readonly CharacterAnimationView _view; //Field offset: 0x18
	private bool _isCop; //Field offset: 0x20

	public CharacterCopRoleAnimationUpdater(IPrimitiveModel<PlayerRoleDescription> characterModelRole, CharacterAnimationView view) { }

	private void SetView() { }

	public override void Update() { }

}

