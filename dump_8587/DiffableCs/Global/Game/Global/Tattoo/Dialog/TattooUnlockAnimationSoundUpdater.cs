namespace Game.Global.Tattoo.Dialog;

public class TattooUnlockAnimationSoundUpdater : IUpdater
{
	private readonly TattooUnlockDialogModel _dialogModel; //Field offset: 0x10
	private readonly TattooGradeInfoViewDescription _tattooGradeViewDescription; //Field offset: 0x18
	private readonly SoundEmitterView _soundEmitterView; //Field offset: 0x20
	private TattooUnlockDialogState _dialogState; //Field offset: 0x28

	public TattooUnlockAnimationSoundUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, TattooUnlockSceneView tattooUnlockSceneView, BattleCharacterModel playerServerModel, IRegisterDisposable disposable) { }

	private void StopSound() { }

	public override void Update() { }

}

