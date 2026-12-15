namespace Game.Global.UI.SkinCenter;

public class SkinCenterSideTabsViewUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterContainerView _emotionsSideTabs; //Field offset: 0x18
	private readonly SkinCenterContainerView _appearanceSideTabs; //Field offset: 0x20
	private readonly SkinCenterContainerView _clothesSideTabs; //Field offset: 0x28
	private readonly SkinCenterContainerView _fAppearanceSideTabs; //Field offset: 0x30
	private readonly SkinCenterContainerView _fClothesSideTabs; //Field offset: 0x38
	private readonly EnumStateElement<ScrollPositionByTabsState> _positionState; //Field offset: 0x40
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"description", "tabView"})]
	private readonly List<ValueTuple`2<CharacterTabDescription, ChosenTabView`1<IdentifiedProperty`1<CharacterTabDescription>>>> _characterTabs; //Field offset: 0x48
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"description", "tabView"})]
	private readonly List<ValueTuple`2<EmotionSlotDescription, ChosenTabView`1<IdentifiedProperty`1<EmotionSlotDescription>>>> _emotionsTabs; //Field offset: 0x50

	public SkinCenterSideTabsViewUpdater(SkinCenterDialogModel dialogModel, List<ChosenTabView`1<IdentifiedProperty`1<CharacterTabDescription>>> characterTabs, List<ChosenTabView`1<IdentifiedProperty`1<EmotionSlotDescription>>> emotionsTabs, SkinCenterContainerView emotionsSideTabs, SkinCenterContainerView appearanceSideTabs, SkinCenterContainerView clothesSideTabs, SkinCenterContainerView fAppearanceSideTabs, SkinCenterContainerView fClothesSideTabs, EnumStateElement<ScrollPositionByTabsState> positionState) { }

	public override void Update() { }

}

