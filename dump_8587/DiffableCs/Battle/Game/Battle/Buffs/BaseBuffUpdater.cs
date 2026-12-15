namespace Game.Battle.Buffs;

public abstract class BaseBuffUpdater : IUpdater
{
	private readonly Transform _buffParent; //Field offset: 0x10
	private readonly CodexBuffsViewDescriptions _buffsViewDescriptions; //Field offset: 0x18
	private readonly IComponentInstantiateContent<PercentBuffView> _buffTemplate; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private IDisposableContent<PercentBuffView> _content; //Field offset: 0x30
	protected readonly ClickableItemsModel<CodexBuffsDescription> ClickableItemsModel; //Field offset: 0x38

	protected PercentBuffView _view
	{
		 get { } //Length: 73
	}

	protected BaseBuffUpdater(Transform buffParent, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	protected PercentBuffView get__view() { }

	public abstract void Update() { }

	protected void UpdateContent(bool isActive, CodexBuffsDescription codexBuffsDescription) { }

	protected void UpdateProgress(long duration, long endTs, bool isIncrease) { }

}

