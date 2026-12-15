namespace Game.Global.Party.Dialog;

public class PartyManagerModelUpdater : IUpdater
{
	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly PartyManagerDialogModel _partyManagerDialogModel; //Field offset: 0x18

	public PartyManagerModelUpdater(PartyModel partyModel, PartyManagerDialogModel partyManagerDialogModel, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

