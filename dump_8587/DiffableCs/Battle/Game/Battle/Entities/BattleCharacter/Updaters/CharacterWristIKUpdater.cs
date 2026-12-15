namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterWristIKUpdater : IUpdater
{
	private readonly PoseIKView _leftWristsPose; //Field offset: 0x10
	private readonly PoseIKView _rightWristsPose; //Field offset: 0x18
	private readonly SelectedItemModel _selectedItem; //Field offset: 0x20
	private readonly IBattleCharacterStateModel _state; //Field offset: 0x28
	private readonly KnockdownModel _knockdownModel; //Field offset: 0x30
	private readonly EmotionModel _emotionModel; //Field offset: 0x38
	private bool _isEnabled; //Field offset: 0x40

	public CharacterWristIKUpdater(CharacterWithWeaponAnimationView animationView, SelectedItemModel selectedItem, IBattleCharacterStateModel state, KnockdownModel knockdownModel, EmotionModel emotionModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__7_0() { }

	public override void Update() { }

}

