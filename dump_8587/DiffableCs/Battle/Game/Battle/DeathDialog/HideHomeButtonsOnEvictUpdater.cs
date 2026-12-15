namespace Game.Battle.DeathDialog;

public class HideHomeButtonsOnEvictUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly DeathScreenModel _model; //Field offset: 0x18
	private readonly bool _wasSelfSettlement; //Field offset: 0x20
	private bool _hadAddress; //Field offset: 0x21

	public HideHomeButtonsOnEvictUpdater(GlobalModel globalModel, DeathScreenModel model) { }

	private bool ShouldShowButton(ReviveButtonModel button) { }

	public override void Update() { }

}

