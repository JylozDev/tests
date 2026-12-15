namespace Game.Battle.Buffs;

public class PartyBuffUpdater : BaseBuffUpdater
{
	private readonly PartyBuffModel _partyBuffModel; //Field offset: 0x40
	private CodexBuffsDescription _buff; //Field offset: 0x48

	public PartyBuffUpdater(Transform buffParent, PartyBuffModel partyBuffModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable) { }

	private static ModifierState GetModifierState(CodexBuffsDescription buff) { }

	public virtual void Update() { }

}

