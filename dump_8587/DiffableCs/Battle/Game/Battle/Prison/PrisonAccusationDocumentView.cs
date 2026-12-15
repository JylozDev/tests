namespace Game.Battle.Prison;

public class PrisonAccusationDocumentView : MonoBehaviour
{
	internal enum PrisonEnterType : int
	{
		BeforeRealmLifetimeEnded = 0,
		AfterRealmLifetimeEnded = 1,
	}

	internal enum ReductionOfTermState : int
	{
		HasReduction = 0,
		NoReduction = 1,
	}

	internal enum TermLimitState : int
	{
		WithinLimit = 0,
		OverLimit = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	[Space]
	private Animation <DocumentAnimation>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Header("СУДЕБНЫЙ ПРИГОВОР")]
	[SerializeField]
	[Space]
	private GameObject <AccusationDocument>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TweenSequence <AccusationTweenAnimation>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Animation <AccusationEndAnimation>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private TextLabel<String> _nameCriminalText; //Field offset: 0x40
	[SerializeField]
	private TextLabel<String> _crimeZoneText; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<PrisonEnterType> <PrisonEnterState>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[Header("Обвинения")]
	[SerializeField]
	[Space]
	private PrisonAccusationLabelView <MurdersAccusationLabelView>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private PrisonAccusationLabelView <ContrabandAccusationLabelView>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Header("Конфисковано")]
	[SerializeField]
	[Space]
	private PrisonAssetLabelView <ThingMoneyText>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private PrisonAssetLabelView <VehicleMoneyText>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private PrisonAssetLabelView <ImmovableMoneyText>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private PrisonAssetLabelView <ClearCashMoneyText>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private PrisonAssetLabelView <LandMoneyText>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[Header("Нелегальные операции")]
	[SerializeField]
	[Space]
	private PrisonAssetLabelView <ClanMoneyText>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private PrisonAssetLabelView <VendorTreeMoneyText>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private PrisonAssetLabelView <BribesMoneyText>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private PrisonAssetLabelView <DebtMoneyText>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[Header("Итог")]
	[SerializeField]
	[Space]
	private PrisonAssetLabelView <RealmAssetsTotalMoneyText>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[Header("Итоговый срок заключения")]
	[SerializeField]
	[Space]
	private TextLabel<Int32> <TotalYearsText>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <TermBeforeLimitText>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <ReductionOfTerm>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ReductionOfTermState> <ReductionOfTermStateElement>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<LocalizedString> <TermLimitHintText>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<TermLimitState> <TermLimitStateElement>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[Header("ОТКАЗАНО")]
	[SerializeField]
	[Space]
	private GameObject <DeviationDocument>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private Animation <DeviationAnimation>k__BackingField; //Field offset: 0xF0
	[SerializeField]
	private TextLabel<String> _deviationNameCriminalText; //Field offset: 0xF8
	[SerializeField]
	private TextLabel<String> _deviationCrimeZoneText; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<PrisonEnterType> <DeviationPrisonEnterState>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String> <DeviationDescriptionText>k__BackingField; //Field offset: 0x110

	public private GameObject AccusationDocument
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Animation AccusationEndAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TweenSequence AccusationTweenAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PrisonAssetLabelView BribesMoneyText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PrisonAssetLabelView ClanMoneyText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PrisonAssetLabelView ClearCashMoneyText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private PrisonAccusationLabelView ContrabandAccusationLabelView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PrisonAssetLabelView DebtMoneyText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Animation DeviationAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<String> DeviationDescriptionText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GameObject DeviationDocument
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<PrisonEnterType> DeviationPrisonEnterState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Animation DocumentAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PrisonAssetLabelView ImmovableMoneyText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PrisonAssetLabelView LandMoneyText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PrisonAccusationLabelView MurdersAccusationLabelView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<PrisonEnterType> PrisonEnterState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PrisonAssetLabelView RealmAssetsTotalMoneyText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Int32> ReductionOfTerm
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<ReductionOfTermState> ReductionOfTermStateElement
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<Int32> TermBeforeLimitText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TextLabel<LocalizedString> TermLimitHintText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<TermLimitState> TermLimitStateElement
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PrisonAssetLabelView ThingMoneyText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> TotalYearsText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PrisonAssetLabelView VehicleMoneyText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PrisonAssetLabelView VendorTreeMoneyText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public PrisonAccusationDocumentView() { }

	[CompilerGenerated]
	public GameObject get_AccusationDocument() { }

	[CompilerGenerated]
	public Animation get_AccusationEndAnimation() { }

	[CompilerGenerated]
	public TweenSequence get_AccusationTweenAnimation() { }

	[CompilerGenerated]
	public PrisonAssetLabelView get_BribesMoneyText() { }

	[CompilerGenerated]
	public PrisonAssetLabelView get_ClanMoneyText() { }

	[CompilerGenerated]
	public PrisonAssetLabelView get_ClearCashMoneyText() { }

	[CompilerGenerated]
	public PrisonAccusationLabelView get_ContrabandAccusationLabelView() { }

	[CompilerGenerated]
	public PrisonAssetLabelView get_DebtMoneyText() { }

	[CompilerGenerated]
	public Animation get_DeviationAnimation() { }

	[CompilerGenerated]
	public TextLabel<String> get_DeviationDescriptionText() { }

	[CompilerGenerated]
	public GameObject get_DeviationDocument() { }

	[CompilerGenerated]
	public EnumStateElement<PrisonEnterType> get_DeviationPrisonEnterState() { }

	[CompilerGenerated]
	public Animation get_DocumentAnimation() { }

	[CompilerGenerated]
	public PrisonAssetLabelView get_ImmovableMoneyText() { }

	[CompilerGenerated]
	public PrisonAssetLabelView get_LandMoneyText() { }

	[CompilerGenerated]
	public PrisonAccusationLabelView get_MurdersAccusationLabelView() { }

	[CompilerGenerated]
	public EnumStateElement<PrisonEnterType> get_PrisonEnterState() { }

	[CompilerGenerated]
	public PrisonAssetLabelView get_RealmAssetsTotalMoneyText() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_ReductionOfTerm() { }

	[CompilerGenerated]
	public EnumStateElement<ReductionOfTermState> get_ReductionOfTermStateElement() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_TermBeforeLimitText() { }

	[CompilerGenerated]
	public TextLabel<LocalizedString> get_TermLimitHintText() { }

	[CompilerGenerated]
	public EnumStateElement<TermLimitState> get_TermLimitStateElement() { }

	[CompilerGenerated]
	public PrisonAssetLabelView get_ThingMoneyText() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_TotalYearsText() { }

	[CompilerGenerated]
	public PrisonAssetLabelView get_VehicleMoneyText() { }

	[CompilerGenerated]
	public PrisonAssetLabelView get_VendorTreeMoneyText() { }

	[CompilerGenerated]
	private void set_AccusationDocument(GameObject value) { }

	[CompilerGenerated]
	private void set_AccusationEndAnimation(Animation value) { }

	[CompilerGenerated]
	private void set_AccusationTweenAnimation(TweenSequence value) { }

	[CompilerGenerated]
	private void set_BribesMoneyText(PrisonAssetLabelView value) { }

	[CompilerGenerated]
	private void set_ClanMoneyText(PrisonAssetLabelView value) { }

	[CompilerGenerated]
	private void set_ClearCashMoneyText(PrisonAssetLabelView value) { }

	[CompilerGenerated]
	private void set_ContrabandAccusationLabelView(PrisonAccusationLabelView value) { }

	[CompilerGenerated]
	private void set_DebtMoneyText(PrisonAssetLabelView value) { }

	[CompilerGenerated]
	private void set_DeviationAnimation(Animation value) { }

	[CompilerGenerated]
	private void set_DeviationDescriptionText(TextLabel<String> value) { }

	[CompilerGenerated]
	private void set_DeviationDocument(GameObject value) { }

	[CompilerGenerated]
	private void set_DeviationPrisonEnterState(EnumStateElement<PrisonEnterType> value) { }

	[CompilerGenerated]
	private void set_DocumentAnimation(Animation value) { }

	[CompilerGenerated]
	private void set_ImmovableMoneyText(PrisonAssetLabelView value) { }

	[CompilerGenerated]
	private void set_LandMoneyText(PrisonAssetLabelView value) { }

	[CompilerGenerated]
	private void set_MurdersAccusationLabelView(PrisonAccusationLabelView value) { }

	[CompilerGenerated]
	private void set_PrisonEnterState(EnumStateElement<PrisonEnterType> value) { }

	[CompilerGenerated]
	private void set_RealmAssetsTotalMoneyText(PrisonAssetLabelView value) { }

	[CompilerGenerated]
	private void set_ReductionOfTerm(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_ReductionOfTermStateElement(EnumStateElement<ReductionOfTermState> value) { }

	[CompilerGenerated]
	private void set_TermBeforeLimitText(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_TermLimitHintText(TextLabel<LocalizedString> value) { }

	[CompilerGenerated]
	private void set_TermLimitStateElement(EnumStateElement<TermLimitState> value) { }

	[CompilerGenerated]
	private void set_ThingMoneyText(PrisonAssetLabelView value) { }

	[CompilerGenerated]
	private void set_TotalYearsText(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_VehicleMoneyText(PrisonAssetLabelView value) { }

	[CompilerGenerated]
	private void set_VendorTreeMoneyText(PrisonAssetLabelView value) { }

	public void SetCrimeZoneText(string name) { }

	public void SetNameCriminalText(string name) { }

}

