namespace Game.Battle.Achievement;

public class AchievementStickersApplyViewUpdater : IUpdater
{
	private readonly PlayerBattleModel _playerBattleModel; //Field offset: 0x10
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x18
	private readonly AchievementsDialogModel _dialogModel; //Field offset: 0x20
	private readonly AchievementViewDescriptions _viewDescriptions; //Field offset: 0x28
	private readonly AchievementSticker[] _stickers; //Field offset: 0x30
	private readonly Boolean[] _isQueued; //Field offset: 0x38
	private readonly Queue<Int32> _applyQueue; //Field offset: 0x40
	private AchievementStickerView _applying; //Field offset: 0x48
	private ZoomAndMoveToTargetMapAction _focusAction; //Field offset: 0x50
	private int _focusIndex; //Field offset: 0x58
	private bool _wasFocusCompleted; //Field offset: 0x5C
	private float _delayLeft; //Field offset: 0x60

	public AchievementStickersApplyViewUpdater(PlayerBattleModel playerBattleModel, PlayerPrefsModel playerPrefsModel, AchievementsDialogModel dialogModel, AchievementViewDescriptions viewDescriptions, AchievementSticker[] stickers) { }

	[CompilerGenerated]
	private void <CreateFocusAction>b__18_0() { }

	private ZoomAndMoveToTargetMapAction CreateFocusAction(int index) { }

	private void EnqueueUnrevealed() { }

	private void PlayApply(int index) { }

	private void StartFocus(int index) { }

	public override void Update() { }

	private void UpdateFocus() { }

	private void UpdateQueue() { }

}

