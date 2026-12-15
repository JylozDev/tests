namespace Game.Battle.Entities.Building.SecurityPanel;

public class SecurityPanelStatusViewUpdater : IStoppedUpdater
{
	private readonly SecurityPanelEntityView _view; //Field offset: 0x10
	private readonly SecurityPanelModel _panelModel; //Field offset: 0x18
	private readonly IComponentInstantiateContent<SoundEmitterView> _content; //Field offset: 0x20
	private readonly SecurityPanelViewDescriptions _securityPanelViewDescriptions; //Field offset: 0x28
	private IDisposableContent<SoundEmitterView> _disposableContent; //Field offset: 0x30
	private bool _isHacked; //Field offset: 0x38

	public SecurityPanelStatusViewUpdater(SecurityPanelEntityView view, SecurityPanelModel panelModel, IComponentInstantiateContent<SoundEmitterView> content, SecurityPanelViewDescriptions securityPanelViewDescriptions, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Stop() { }

	public override void Update() { }

	private void UpdateHacked(bool isHacked) { }

}

