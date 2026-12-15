namespace Game.Global.UI;

public class UiCameraCanvasView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Камера, необходимая для рендера Canvas в отдельном URP, чтобы потом сделать блюр вместе с содержимым UiCanvas")]
	private Camera <UiCamera>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Canvas, который при RenderMode.ScreenSpaceCamera дополнительно будет блюриться")]
	private Canvas <UiCanvas>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("NoScaleCanvas, который должен менять свой RenderMode совместно с UiCanvas. Это нужно для того, чтобы он не рисовался поверх")]
	private Canvas <NoScaleCanvas>k__BackingField; //Field offset: 0x30
	[SerializeField]
	[Tooltip("Счетчик, выдающий количество компонентов UIBlurReceiver внутри себя. Нужен для включения блюра")]
	private UIBlurReceiverCounterContainer _counterContainerToStartRenderWithBlur; //Field offset: 0x38
	private Camera[] _baseCameras; //Field offset: 0x40
	private InBattleSettingsModel _inBattleSettingsModel; //Field offset: 0x48
	private List<IScreenModel> _nonBlurrableScreens; //Field offset: 0x50

	public RenderMode CurrentRenderMode
	{
		 get { } //Length: 29
	}

	public private Canvas NoScaleCanvas
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Camera UiCamera
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Canvas UiCanvas
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public UiCameraCanvasView() { }

	private void AddUiCameraToStackDisableTAA() { }

	public RenderMode get_CurrentRenderMode() { }

	[CompilerGenerated]
	public Canvas get_NoScaleCanvas() { }

	[CompilerGenerated]
	public Camera get_UiCamera() { }

	[CompilerGenerated]
	public Canvas get_UiCanvas() { }

	public void Initialize(InBattleSettingsModel inBattleSettingsModel, Camera[] baseCameras, List<IScreenModel> nonBlurrableScreens) { }

	private void LateUpdate() { }

	private void RemoveUiCameraFromStackEnableTAA() { }

	[CompilerGenerated]
	private void set_NoScaleCanvas(Canvas value) { }

	[CompilerGenerated]
	private void set_UiCamera(Camera value) { }

	[CompilerGenerated]
	private void set_UiCanvas(Canvas value) { }

	public void SetRenderType(CameraRenderType renderType) { }

}

