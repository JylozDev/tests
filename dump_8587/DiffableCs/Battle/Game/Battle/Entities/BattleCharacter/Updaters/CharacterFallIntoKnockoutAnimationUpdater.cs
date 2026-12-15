namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterFallIntoKnockoutAnimationUpdater : IUpdater
{
	private readonly CharacterAnimationView _animationView; //Field offset: 0x10
	private readonly KnockoutModel _knockout; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public CharacterFallIntoKnockoutAnimationUpdater(CharacterAnimationView animationView, KnockoutModel knockout, INow now) { }

	public override void Update() { }

}

