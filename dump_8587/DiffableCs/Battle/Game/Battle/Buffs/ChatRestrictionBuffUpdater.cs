namespace Game.Battle.Buffs;

public class ChatRestrictionBuffUpdater : BaseBuffUpdater
{
	private readonly ChatRestrictionModel _chatRestrictionModel; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48

	public ChatRestrictionBuffUpdater(Transform buffParent, ChatRestrictionModel chatRestrictionModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	public virtual void Update() { }

}

