namespace Game.Global.Reputation;

public class ReputationWeaponCharactersViewUpdater : IUpdater
{
	private readonly SkinLoadingModel<String> _loadingModel; //Field offset: 0x10
	private readonly WeaponSkinViewDescriptions _viewDescriptions; //Field offset: 0x18
	private readonly ReputationSceneModel _reputationSceneModel; //Field offset: 0x20
	private readonly CharacterTemporaryModel _character; //Field offset: 0x28
	private readonly Transform _maleWeaponParent; //Field offset: 0x30
	private readonly Transform _femaleWeaponParent; //Field offset: 0x38
	private IDisposableContent<WeaponMaterialView> _maleDisposable; //Field offset: 0x40
	private IDisposableContent<WeaponMaterialView> _femaleDisposable; //Field offset: 0x48

	public ReputationWeaponCharactersViewUpdater(SkinLoadingModel<String> loadingModel, WeaponSkinViewDescriptions viewDescriptions, ReputationSceneModel reputationSceneModel, Transform maleWeaponParent, Transform femaleWeaponParent, IRegisterDisposable registerDisposable) { }

	private void CreateWeapon() { }

	private void Dispose() { }

	public override void Update() { }

}

