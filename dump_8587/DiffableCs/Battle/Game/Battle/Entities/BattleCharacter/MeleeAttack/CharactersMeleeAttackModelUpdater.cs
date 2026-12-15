namespace Game.Battle.Entities.BattleCharacter.MeleeAttack;

public class CharactersMeleeAttackModelUpdater : IUpdater
{
	private readonly CharactersMeleeAttackModel _charactersMeleeAttackModel; //Field offset: 0x10
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x18
	private readonly MeleeAttackModel _meleeAttackModel; //Field offset: 0x20
	private readonly TimeModel _timeModel; //Field offset: 0x28
	private readonly ISetNow _now; //Field offset: 0x30
	private long _tickIndex; //Field offset: 0x38
	private bool _isHandled; //Field offset: 0x40

	public CharactersMeleeAttackModelUpdater(CharactersMeleeAttackModel charactersMeleeAttackModel, BattleCharacterModel battleCharacterModel, TimeModel timeModel, ISetNow now) { }

	public override void Update() { }

}

