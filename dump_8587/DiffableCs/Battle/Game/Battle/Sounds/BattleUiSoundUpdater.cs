namespace Game.Battle.Sounds;

public class BattleUiSoundUpdater : IUpdater
{
	private readonly BattleUISoundsViewDescription _soundsDescription; //Field offset: 0x10
	private readonly BattleUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly GameObject _uiEventObject; //Field offset: 0x20

	public BattleUiSoundUpdater(BattleUISoundsViewDescription soundsDescription, BattleUISoundModel uiSoundModel, GameObject uiEventObject, IRegisterDisposable registerDisposable) { }

	private void Init() { }

	private void PlaySound(BattleUISoundType uiSoundType) { }

	public override void Update() { }

}

