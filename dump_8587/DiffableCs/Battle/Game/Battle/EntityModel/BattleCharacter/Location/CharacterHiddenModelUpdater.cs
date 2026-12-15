namespace Game.Battle.EntityModel.BattleCharacter.Location;

public class CharacterHiddenModelUpdater : IUpdater
{
	private readonly IsHiddenModel _hidden; //Field offset: 0x10
	private readonly HidingInteractionView _interactionView; //Field offset: 0x18
	private readonly CrouchModel _crouchModel; //Field offset: 0x20

	public CharacterHiddenModelUpdater(IsHiddenModel hidden, HidingInteractionView interactionView, CrouchModel crouchModel) { }

	public override void Update() { }

}

