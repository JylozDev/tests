namespace Game.Battle.EntityModel.Player;

public class PlayerCrouchDitheringUpdater : IUpdater
{
	private readonly CharacterCustomizationView _customizationView; //Field offset: 0x10
	private readonly CharacterCrouchModel _crouchModel; //Field offset: 0x18
	private readonly PlayerRotationInputModel _rotationInput; //Field offset: 0x20
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x28
	private readonly PlayerCameraViewDescriptions _playerCameraViewDescriptions; //Field offset: 0x30
	private readonly Action<Material> _enableDithering; //Field offset: 0x38
	private readonly Action<Material> _disableDithering; //Field offset: 0x40
	private bool _isDithering; //Field offset: 0x48
	private float _alpha; //Field offset: 0x4C

	public PlayerCrouchDitheringUpdater(CharacterCustomizationView customizationView, CharacterCrouchModel crouchModel, PlayerRotationInputModel rotationInput, IBattleCharacterStateModel stateModel, PlayerCameraViewDescriptions playerCameraViewDescriptions, IRegisterDisposable registerDisposable) { }

	private static void DisableDithering(Material material) { }

	private void EnableDithering(Material material) { }

	private float GetAlpha() { }

	private void StopDithering() { }

	public override void Update() { }

}

