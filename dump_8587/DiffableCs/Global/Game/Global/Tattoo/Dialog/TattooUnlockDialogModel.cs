namespace Game.Global.Tattoo.Dialog;

public class TattooUnlockDialogModel : ScreenModel
{
	internal enum TattooUnlockAvailability : int
	{
		Unavailable = 0,
		Available = 1,
		NothingToUnlock = 2,
	}

	internal enum TattooUnlockDialogState : int
	{
		StartBlackScreen = 0,
		PlayingBlackScreen = 1,
		LoadingAnimation = 2,
		StartAnimation = 3,
		TattooAnimation = 4,
		AnimationFinished = 5,
		LoadingSkinCenter = 6,
		ExitBlackScreen = 7,
		PlayingExitBlackScreen = 8,
		Exit = 9,
	}

	[CompilerGenerated]
	private TattooDescription <CurrentDescription>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private TattooDescription <NextDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <CurrentGradeImprisonmentIndex>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <NextGradeImprisonmentIndex>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private TattooUnlockDialogState <DialogState>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private TattooUnlockAvailability <UnlockState>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private LocationTattooUnlockDescription <LocationDescription>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ImprisonmentAwardItemDescription <AwardItemDescription>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private CharacterSexDescription <Sex>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private SkinLoadingModel<CustomizationMaleSnapshotModel> <MaleLoadingModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private SkinLoadingModel<CustomizationFemaleSnapshotModel> <FemaleLoadingModel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsButtonHighlightActive>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly List<ImprisonmentAwardItemDescription> <PredictedClaimedItems>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private int <PredictionRevision>k__BackingField; //Field offset: 0x70

	public ImprisonmentAwardItemDescription AwardItemDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TattooDescription CurrentDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int CurrentGradeImprisonmentIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public TattooUnlockDialogState DialogState
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private SkinLoadingModel<CustomizationFemaleSnapshotModel> FemaleLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsAnimating
	{
		 get { } //Length: 28
	}

	public bool IsButtonHighlightActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsLoading
	{
		 get { } //Length: 23
	}

	public private LocationTattooUnlockDescription LocationDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinLoadingModel<CustomizationMaleSnapshotModel> MaleLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TattooDescription NextDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int NextGradeImprisonmentIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public List<ImprisonmentAwardItemDescription> PredictedClaimedItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private int PredictionRevision
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private CharacterSexDescription Sex
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int TattooGrade
	{
		 get { } //Length: 6
	}

	public TattooUnlockAvailability UnlockState
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public TattooUnlockDialogModel() { }

	public void Close() { }

	[CompilerGenerated]
	public ImprisonmentAwardItemDescription get_AwardItemDescription() { }

	[CompilerGenerated]
	public TattooDescription get_CurrentDescription() { }

	[CompilerGenerated]
	public int get_CurrentGradeImprisonmentIndex() { }

	[CompilerGenerated]
	public TattooUnlockDialogState get_DialogState() { }

	[CompilerGenerated]
	public SkinLoadingModel<CustomizationFemaleSnapshotModel> get_FemaleLoadingModel() { }

	public bool get_IsAnimating() { }

	[CompilerGenerated]
	public bool get_IsButtonHighlightActive() { }

	public bool get_IsLoading() { }

	[CompilerGenerated]
	public LocationTattooUnlockDescription get_LocationDescription() { }

	[CompilerGenerated]
	public SkinLoadingModel<CustomizationMaleSnapshotModel> get_MaleLoadingModel() { }

	[CompilerGenerated]
	public TattooDescription get_NextDescription() { }

	[CompilerGenerated]
	public int get_NextGradeImprisonmentIndex() { }

	[CompilerGenerated]
	public List<ImprisonmentAwardItemDescription> get_PredictedClaimedItems() { }

	[CompilerGenerated]
	public int get_PredictionRevision() { }

	[CompilerGenerated]
	public CharacterSexDescription get_Sex() { }

	public int get_TattooGrade() { }

	[CompilerGenerated]
	public TattooUnlockAvailability get_UnlockState() { }

	public void Open(LocationTattooUnlockDescription locationDescription, ImprisonmentAwardItemDescription awardItemDescription, CharacterSexDescription sex) { }

	public void PredictClaim(ImprisonmentAwardItemDescription itemDescription) { }

	public void RollbackPredictedClaim(ImprisonmentAwardItemDescription itemDescription) { }

	[CompilerGenerated]
	public void set_AwardItemDescription(ImprisonmentAwardItemDescription value) { }

	[CompilerGenerated]
	public void set_CurrentDescription(TattooDescription value) { }

	[CompilerGenerated]
	public void set_CurrentGradeImprisonmentIndex(int value) { }

	[CompilerGenerated]
	public void set_DialogState(TattooUnlockDialogState value) { }

	[CompilerGenerated]
	private void set_FemaleLoadingModel(SkinLoadingModel<CustomizationFemaleSnapshotModel> value) { }

	[CompilerGenerated]
	public void set_IsButtonHighlightActive(bool value) { }

	[CompilerGenerated]
	private void set_LocationDescription(LocationTattooUnlockDescription value) { }

	[CompilerGenerated]
	private void set_MaleLoadingModel(SkinLoadingModel<CustomizationMaleSnapshotModel> value) { }

	[CompilerGenerated]
	public void set_NextDescription(TattooDescription value) { }

	[CompilerGenerated]
	public void set_NextGradeImprisonmentIndex(int value) { }

	[CompilerGenerated]
	private void set_PredictionRevision(int value) { }

	[CompilerGenerated]
	private void set_Sex(CharacterSexDescription value) { }

	[CompilerGenerated]
	public void set_UnlockState(TattooUnlockAvailability value) { }

}

