namespace Game.Global;

public class CommunitySelectionDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public InputHandlersManager inputHandlersManager; //Field offset: 0x10
		public CommunitySelectionDialogInputHandler inputHandler; //Field offset: 0x18
		public List<IDisposable> cardContents; //Field offset: 0x20
		public IDisposableContent<CommunitySelectionDialogView> content; //Field offset: 0x28

		public <>c__DisplayClass2_0() { }

		internal void <.ctor>b__0() { }

	}

	private const float _centsInUsd = 100; //Field offset: 0x0
	private readonly IUpdater[] _updaters; //Field offset: 0x10

	public CommunitySelectionDialogUpdater(CommunitySelectionDialogModel dialogModel, SwitchRealmDialogModel switchRealmDialogModel, GlobalModel globalModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, IRoomConnection regionUserRoom, RealmTypeViewDescriptions realmTypeViewDescriptions, SwitchRealmLocalization switchRealmLocalization, IComponentInstantiateContent<CommunitySelectionDialogView> dialogTemplate, IComponentInstantiateContent<CommunityCardView> cardTemplate, IComponentInstantiateContent<RealmRequirementView> requirementTemplate, InputActions inputActions, InputHandlersManager inputHandlersManager, RectTransform parent, IRegisterDisposable disposable) { }

	private static CommunityCardViews CreateCard(RealmTypeViewDescription description, int requiredImprisonmentYears, float requiredTransactionsTotalUsd, IReadOnlyList<RealmSystemRequirement> systemRequirements, IComponentInstantiateContent<CommunityCardView> cardTemplate, IComponentInstantiateContent<RealmRequirementView> requirementTemplate, CommunitySelectionDialogView view, List<IDisposable> contents) { }

	private static RealmRequirementView CreateRequirement(IText text, HelpButtonState helpButtonState, IComponentInstantiateContent<RealmRequirementView> requirementTemplate, CommunityCardView card, List<IDisposable> contents) { }

	public override void Update() { }

}

