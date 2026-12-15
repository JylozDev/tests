namespace Game.ClientBuildInspector;

public class ClientBuildInspectorBinder
{
	private readonly List<IClientBuildInspectorReporter> _reporters; //Field offset: 0x10
	private readonly ClientBuildInspectorView _view; //Field offset: 0x18
	private readonly CursorLockModel _cursorLockModel; //Field offset: 0x20
	private readonly InputAction _inspectorAction; //Field offset: 0x28
	private readonly string _publicKeyXml; //Field offset: 0x30

	private ClientBuildInspectorBinder(Game game, ClientBuildInspectorView view, Options options) { }

	public static void Bind(Game game, ClientBuildInspectorView view, Options options) { }

	private string BuildReport() { }

	private void HideInspector() { }

	private void OnInspectorPerformed(CallbackContext context) { }

	private void SaveReport() { }

}

