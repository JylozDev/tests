namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterSurrenderAnimationUpdater : IUpdater
{
	private readonly SurrenderStateModel _surrenderStateModel; //Field offset: 0x10
	private readonly CharacterAnimationView _animationView; //Field offset: 0x18
	private readonly KnockdownModel _knockdownModel; //Field offset: 0x20
	private bool _isSurrender; //Field offset: 0x28

	public CharacterSurrenderAnimationUpdater(SurrenderStateModel surrenderStateModel, CharacterAnimationView animationView, KnockdownModel knockdownModel) { }

	public override void Update() { }

}

