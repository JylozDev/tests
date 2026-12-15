namespace Game.Battle.Entities.BattleCharacter.Stats.Updaters;

public class CharacterOverlayViewUpdater : IUpdater
{
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x10
	private readonly RectTransform _hpBarsParent; //Field offset: 0x18
	private readonly IComponentInstantiateContent<CharacterOverlayStatView> _template; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly HudSortedViewsModel _hudSortedViewsModel; //Field offset: 0x30
	private readonly UserColorViewDescriptions _userColorViewDescriptions; //Field offset: 0x38
	private readonly BattleModel _battleModel; //Field offset: 0x40
	private readonly GlobalModel _globalModel; //Field offset: 0x48
	private readonly IRegisterDisposable _registerDisposable; //Field offset: 0x50
	private readonly OverlayModel _overlayModel; //Field offset: 0x58
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Content", "SortedView"})]
	private readonly Dictionary<BattleCharacterSlotModel, ValueTuple`2<IDisposableContent`1<CharacterOverlayStatView>, SortedView>> _overlayViews; //Field offset: 0x60
	private readonly List<BattleCharacterSlotModel> _removeList; //Field offset: 0x68

	public CharacterOverlayViewUpdater(RectTransform hpBarsParent, IComponentInstantiateContent<CharacterOverlayStatView> template, INow now, HudSortedViewsModel hudSortedViewsModel, BattleModel battleModel, GlobalModel globalModel, UserColorViewDescriptions userColorViewDescriptions, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__12_0() { }

	private void AddUpdate() { }

	private void RemoveUpdate() { }

	public override void Update() { }

	private void UpdateView(CharacterOverlayStatView view, BattleCharacterSlotModel slot, CharacterOverlayModel model, float distance) { }

	private void UpdateViews() { }

}

