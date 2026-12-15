namespace Game.Battle.Entities.BattleCharacter.Weapon;

public class CharacterShowGlassBreakerUpdater : IUpdater
{
	private readonly AnimationStateAssistant _animationStateAssistant; //Field offset: 0x10
	private readonly IComponentInstantiateContent<Transform> _glassBreakerTemplate; //Field offset: 0x18
	private readonly Transform _parent; //Field offset: 0x20
	private IDisposableContent<Transform> _glassBreaker; //Field offset: 0x28
	private bool _isVisible; //Field offset: 0x30

	public CharacterShowGlassBreakerUpdater(AnimationStateAssistant animationStateAssistant, BattleScreenContent battleScreenContent, BattleCharacterEntityView characterEntityView, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	public override void Update() { }

}

