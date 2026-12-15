namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterSetArrestedAnimationUpdater : IUpdater
{
	private readonly CharacterAnimationView _viewAnimationView; //Field offset: 0x10
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x18
	private readonly ArrestTargetModel _arrestTargetModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private bool _isArrestingActive; //Field offset: 0x30
	private bool _isGettingArrestedActive; //Field offset: 0x31
	private bool _isGettingUpActive; //Field offset: 0x32
	private bool _isKnockedOut; //Field offset: 0x33

	public CharacterSetArrestedAnimationUpdater(CharacterAnimationView viewAnimationView, BattleCharacterModel battleCharacterModel, INow now) { }

	private void ResolveArresting() { }

	private void ResolveGettingArrested() { }

	private void ResolveGettingUp() { }

	public override void Update() { }

}

