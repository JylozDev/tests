namespace Game.Global.UI.SkinCenter;

public class SkinCenterDialogModel : ScreenModel, ISexModel
{
	[CompilerGenerated]
	private Action <OnConfirmAction>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private SkinCenterTab <CurrentTab>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <ReputationId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly SkinCenterSceneModel <SkinCenterSceneModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sizeDelta", "normalizedPosition"})]
	private readonly Dictionary<SkinCenterTab, ValueTuple`2<Vector2, Single>> <CachedScrollWithStickyHeadersNormalizedPositions>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sizeDelta", "normalizedPosition"})]
	private readonly Dictionary<SkinCenterTab, ValueTuple`2<Vector2, Single>> <CachedSlicedScrollNormalizedPositions>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly SkinCenterConfirmModel <ConfirmModel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly SkinCenterBreadcrumbModel <BreadcrumbModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly SkinCenterContextsModel <ContextsModel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly BattlePassRewardsModel <BattlePassRewardsModel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly TooltipModel <TooltipModel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private SkinCenterTab <RequestingTab>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private string <RequestingItemId>k__BackingField; //Field offset: 0x78

	public BattlePassRewardsModel BattlePassRewardsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkinCenterBreadcrumbModel BreadcrumbModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sizeDelta", "normalizedPosition"})]
	public Dictionary<SkinCenterTab, ValueTuple`2<Vector2, Single>> CachedScrollWithStickyHeadersNormalizedPositions
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sizeDelta", "normalizedPosition"})]
	public Dictionary<SkinCenterTab, ValueTuple`2<Vector2, Single>> CachedSlicedScrollNormalizedPositions
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterSexDescription CharacterSex
	{
		 get { } //Length: 86
	}

	public SkinCenterConfirmModel ConfirmModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkinCenterContextsModel ContextsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkinCenterTab CurrentTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsItemPreview
	{
		 get { } //Length: 204
	}

	private override CharacterSexDescription Models.Models.CustomizationModel.ISexModel.Sex
	{
		private get { } //Length: 86
	}

	public Action OnConfirmAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string ReputationId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private string RequestingItemId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterTab RequestingTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterSceneModel SkinCenterSceneModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TooltipModel TooltipModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkinCenterDialogModel() { }

	public void ApplyRequestingItem() { }

	[CompilerGenerated]
	public BattlePassRewardsModel get_BattlePassRewardsModel() { }

	[CompilerGenerated]
	public SkinCenterBreadcrumbModel get_BreadcrumbModel() { }

	[CompilerGenerated]
	public Dictionary<SkinCenterTab, ValueTuple`2<Vector2, Single>> get_CachedScrollWithStickyHeadersNormalizedPositions() { }

	[CompilerGenerated]
	public Dictionary<SkinCenterTab, ValueTuple`2<Vector2, Single>> get_CachedSlicedScrollNormalizedPositions() { }

	public CharacterSexDescription get_CharacterSex() { }

	[CompilerGenerated]
	public SkinCenterConfirmModel get_ConfirmModel() { }

	[CompilerGenerated]
	public SkinCenterContextsModel get_ContextsModel() { }

	[CompilerGenerated]
	public SkinCenterTab get_CurrentTab() { }

	public bool get_IsItemPreview() { }

	[CompilerGenerated]
	public Action get_OnConfirmAction() { }

	[CompilerGenerated]
	public string get_ReputationId() { }

	[CompilerGenerated]
	public string get_RequestingItemId() { }

	[CompilerGenerated]
	public SkinCenterTab get_RequestingTab() { }

	[CompilerGenerated]
	public SkinCenterSceneModel get_SkinCenterSceneModel() { }

	[CompilerGenerated]
	public TooltipModel get_TooltipModel() { }

	private static SkinCenterNavigationTabs GetDefaultTab(DeviceId deviceId, long now) { }

	private override CharacterSexDescription Models.Models.CustomizationModel.ISexModel.get_Sex() { }

	public void Open(DeviceId deviceId, long now) { }

	public void OpenByCharacter(CharacterSexDescription sex) { }

	public void OpenByItem(SkinCenterTab tab, string id) { }

	public void OpenByTab(SkinCenterNavigationTabs tab) { }

	public void RejectRequestingTab() { }

	public void RequestToChangeTab(SkinCenterTab tab) { }

	public void RequestToChangeTab(SkinCenterTab tab, string itemId) { }

	public void ResolveRequestingTab() { }

	[CompilerGenerated]
	public void set_CurrentTab(SkinCenterTab value) { }

	[CompilerGenerated]
	public void set_OnConfirmAction(Action value) { }

	[CompilerGenerated]
	public void set_ReputationId(string value) { }

	[CompilerGenerated]
	private void set_RequestingItemId(string value) { }

	[CompilerGenerated]
	private void set_RequestingTab(SkinCenterTab value) { }

}

