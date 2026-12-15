namespace Game.Battle.Laptop;

public class ResetDialogByVigilantNpcUpdater : IUpdater
{
	private readonly VigilantNpcModel _vigilantNpcModel; //Field offset: 0x10
	private readonly ScreenModel _dialogModel; //Field offset: 0x18

	public ResetDialogByVigilantNpcUpdater(VigilantNpcModel vigilantNpcModel, ScreenModel dialogModel) { }

	public override void Update() { }

}

