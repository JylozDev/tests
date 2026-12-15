namespace Game.Global.UI;

public class UiCanvasRenderModeUpdater : IUpdater
{
	private readonly UiCameraCanvasView _uiCameraCanvasView; //Field offset: 0x10
	private readonly IReadOnlyList<GameObject> _roots; //Field offset: 0x18
	private RenderMode _renderMode; //Field offset: 0x20

	public UiCanvasRenderModeUpdater(UiCameraCanvasView uiCameraCanvasView, IReadOnlyList<GameObject> roots) { }

	public override void Update() { }

}

