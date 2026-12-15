namespace Game.Battle.Buffs;

public class BuffsInputUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly IUpdater _updater; //Field offset: 0x18

	public BuffsInputUpdater(GlobalModel globalModel, ClickableItemsModel<CodexBuffsDescription> codexClickableItemsModel) { }

	private void OnClicked(CodexBuffsDescription description) { }

	public override void Update() { }

}

