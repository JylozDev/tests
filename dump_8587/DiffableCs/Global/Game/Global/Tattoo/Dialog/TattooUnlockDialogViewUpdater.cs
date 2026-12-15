namespace Game.Global.Tattoo.Dialog;

public class TattooUnlockDialogViewUpdater : IUpdater
{
	private readonly TattooUnlockDialogModel _dialogModel; //Field offset: 0x10
	private readonly TattooUnlockAnimationSubdialogView _animationDialogView; //Field offset: 0x18
	private readonly TattooViewDescriptions _viewDescriptions; //Field offset: 0x20
	private readonly TattooUnlockInfoViewDescriptions _tattooUnlockInfoViewDescriptions; //Field offset: 0x28
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel; //Field offset: 0x30
	private readonly Text<Int32> _disableNextRewardLocalized; //Field offset: 0x38
	private readonly Text<Int32> _availableNextRewardLocalized; //Field offset: 0x40
	private TattooDescription _tattooDescription; //Field offset: 0x48
	private int _currentGradeImprisonmentIndex; //Field offset: 0x50
	private int _nextGradeImprisonmentIndex; //Field offset: 0x54
	private int _gradeImprisonmentYear; //Field offset: 0x58
	private bool _isRewardAvailable; //Field offset: 0x5C

	public TattooUnlockDialogViewUpdater(TattooUnlockDialogModel dialogModel, TattooUnlockDialogView dialogView, TattooViewDescriptions viewDescriptions, TattooUnlockInfoViewDescriptions tattooUnlockInfoViewDescriptions, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__12_0() { }

	public override void Update() { }

	private void UpdateButtonPointers() { }

	private void UpdateButtons() { }

	private void UpdateDialogData() { }

}

