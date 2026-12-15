namespace Game.Global.SkinCenter.Scene;

public class SkinCenterHeadOffsetUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly CharacterTemporaryModel _customizationModel; //Field offset: 0x20
	private readonly ISkinLoadingModel _loadingModel; //Field offset: 0x28
	private readonly SkinCenterHeadRotationView _headRotationView; //Field offset: 0x30
	private readonly CharacterSexDescription _targetSex; //Field offset: 0x38
	private readonly CharacterHeadsViewDescription _maleHeadsViewDescription; //Field offset: 0x40
	private readonly CharacterFHeadsViewDescription _femaleHeadsViewDescription; //Field offset: 0x48
	private bool _shouldAnimate; //Field offset: 0x50
	private bool _isAnimating; //Field offset: 0x51
	private float _animationTime; //Field offset: 0x54
	private string _targetHeadId; //Field offset: 0x58
	private Quaternion _startNeckRotationOffset; //Field offset: 0x60
	private Quaternion _startHeadRotationOffset; //Field offset: 0x70
	private Vector3 _startEyesLookAtOffset; //Field offset: 0x80
	private Vector3 _startEyelidsLookAtOffset; //Field offset: 0x8C
	private Quaternion _targetNeckRotationOffset; //Field offset: 0x98
	private Quaternion _targetHeadRotationOffset; //Field offset: 0xA8
	private Vector3 _targetEyesLookAtOffset; //Field offset: 0xB8
	private Vector3 _targetEyelidsLookAtOffset; //Field offset: 0xC4

	public SkinCenterHeadOffsetUpdater(SkinCenterDialogModel dialogModel, SkinCenterCharacterView characterView, CharacterSexDescription targetSex, CustomizerViewDescription customizerViewDescription) { }

	private bool IsInCharacterTab() { }

	private bool IsInCharacterTab(SkinCenterTab tab) { }

	private void ResetStartValues() { }

	private void ResetTargetValues() { }

	private bool TryUpdateTargetHeadId() { }

	public override void Update() { }

	private void UpdateTargetValuesFromTargetHead() { }

}

