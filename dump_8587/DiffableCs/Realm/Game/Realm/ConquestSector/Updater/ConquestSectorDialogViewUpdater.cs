namespace Game.Realm.ConquestSector.Updater;

public class ConquestSectorDialogViewUpdater : IUpdater
{
	private readonly ConquestSectorDialogModel _model; //Field offset: 0x10
	private readonly ConquestSectorDialogView _view; //Field offset: 0x18
	private Money _money; //Field offset: 0x20

	public ConquestSectorDialogViewUpdater(ConquestSectorDialogModel model, ConquestSectorDialogView view, SectorsViewDescription sectorsViewDescription, GlobalLocalizationKeys localizationKeys, RealmVersion realmVersion) { }

	public override void Update() { }

}

