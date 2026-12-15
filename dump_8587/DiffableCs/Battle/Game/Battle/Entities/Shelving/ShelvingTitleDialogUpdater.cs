namespace Game.Battle.Entities.Shelving;

public class ShelvingTitleDialogUpdater : UpdaterPoolItem, IUpdater
{
	private CargoCollectionDialogView _cargoCollectionDialogView; //Field offset: 0x20
	private ShelvingViewDescriptions _shelvingViewDescriptions; //Field offset: 0x28
	private DescriptionModel<LocationShelvingDescription> _descriptionModel; //Field offset: 0x30
	private LocationShelvingDescription _currentDescription; //Field offset: 0x38

	public ShelvingTitleDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ShelvingTitleDialogUpdater Init(CargoCollectionDialogView cargoCollectionDialogView, ShelvingViewDescriptions shelvingViewDescriptions, DescriptionModel<LocationShelvingDescription> descriptionModel) { }

	protected virtual void OnUpdate() { }

}

