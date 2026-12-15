namespace Game.Battle.Entities.Player.Reload;

public class CharacterReloadingAnimationUpdater : IUpdater
{
	private readonly CharacterReloadingModel _reloadingModel; //Field offset: 0x10
	private readonly CharacterAnimationView _animationView; //Field offset: 0x18
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x20
	private readonly AnimationStateAssistant _animationStateAssistant; //Field offset: 0x28
	private bool _isReloading; //Field offset: 0x30
	private bool _wasReloading; //Field offset: 0x31
	private float _startTime; //Field offset: 0x34
	private int _startCastIndex; //Field offset: 0x38
	private int _castIndex; //Field offset: 0x3C

	public CharacterReloadingAnimationUpdater(CharacterReloadingModel reloadingModel, CharacterAnimationView animationView, SelectedWeaponModel selectedWeaponModel) { }

	private void DelayReloadingUntilOverrideLayerFinishItsWork(ref bool isReloading, ref float progress, ref int castIndex) { }

	public override void Update() { }

}

