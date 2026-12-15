namespace Game.Battle.EntityModel.Container;

public class ContainerUnderDrillUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private ContainerEntityView _view; //Field offset: 0x20
	private ContainerModel _containerModel; //Field offset: 0x28
	private ContainersViewDescriptions _viewDescriptions; //Field offset: 0x30
	private INow _now; //Field offset: 0x38
	private IDisposableContent<ContainerDrillView> _drillViewInstance; //Field offset: 0x40
	private bool _isVisible; //Field offset: 0x48

	public ContainerUnderDrillUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	private ContainerDrillState GetState() { }

	public ContainerUnderDrillUpdater Init(ContainerEntityView view, ContainerModel containerModel, ContainersViewDescriptions viewDescriptions, INow now) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateVisible(bool isVisible) { }

}

