namespace Game.Global.UI;

public class UiContainersView : MonoBehaviour
{
	[CompilerGenerated]
	[Header("Контейнеры")]
	[SerializeField]
	[Tooltip("Контейнер для HUD, который не предполагает скейл (например, прицел)")]
	private RectTransform <HudNoScaleContainer>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Header("Контейнеры с блюром камеры")]
	[SerializeField]
	[Tooltip("Контейнер для основного HUD игры")]
	private RectTransform <HudContainer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Основной контейнер для диалогов")]
	private RectTransform <DialogContainer>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Контейнер для HUD, который необходимо отобразить поверх диалогов")]
	private RectTransform <TopHudContainer>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Header("Контейнеры с блюром камеры, хада и диалогов из DialogContainer")]
	[SerializeField]
	[Tooltip("Контейнер для диалогов, отображаемых поверх основных диалогов (например, модальное окно)")]
	private RectTransform <TopDialogContainer>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Самый верхний контейнер для HUD на весь экран. Необходим для служебных/системных элементов (различные уведомления + тултипы)")]
	private RectTransform <NotificationHudContainer>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Самый верхний контейнер для небольших попап-уведомлений поверх NotificationHudContainer. Ограничен по ширине, чтобы на широких экранах попапы не уезжали к краю")]
	private RectTransform <NotificationPopupContainer>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Самый верхний контейнер для диалогов. Необходим для системных окон")]
	private RectTransform <SystemDialogContainer>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Header("Дополнительно")]
	[SerializeField]
	private RectTransform <RectCanvas>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Canvas <HasScaleCanvas>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private CanvasScaler <NoScaleCanvasScalier>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private UiCameraCanvasView <UiCameraCanvasView>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[Header("Id")]
	[SerializeField]
	private TextLabel<String, Int32, String> <IdLabel>k__BackingField; //Field offset: 0x80

	public private RectTransform DialogContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Canvas HasScaleCanvas
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform HudContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform HudNoScaleContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<String, Int32, String> IdLabel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private CanvasScaler NoScaleCanvasScalier
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform NotificationHudContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform NotificationPopupContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform RectCanvas
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform SystemDialogContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform TopDialogContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform TopHudContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private UiCameraCanvasView UiCameraCanvasView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public UiContainersView() { }

	[CompilerGenerated]
	public RectTransform get_DialogContainer() { }

	[CompilerGenerated]
	public Canvas get_HasScaleCanvas() { }

	[CompilerGenerated]
	public RectTransform get_HudContainer() { }

	[CompilerGenerated]
	public RectTransform get_HudNoScaleContainer() { }

	[CompilerGenerated]
	public TextLabel<String, Int32, String> get_IdLabel() { }

	[CompilerGenerated]
	public CanvasScaler get_NoScaleCanvasScalier() { }

	[CompilerGenerated]
	public RectTransform get_NotificationHudContainer() { }

	[CompilerGenerated]
	public RectTransform get_NotificationPopupContainer() { }

	[CompilerGenerated]
	public RectTransform get_RectCanvas() { }

	[CompilerGenerated]
	public RectTransform get_SystemDialogContainer() { }

	[CompilerGenerated]
	public RectTransform get_TopDialogContainer() { }

	[CompilerGenerated]
	public RectTransform get_TopHudContainer() { }

	[CompilerGenerated]
	public UiCameraCanvasView get_UiCameraCanvasView() { }

	[CompilerGenerated]
	private void set_DialogContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_HasScaleCanvas(Canvas value) { }

	[CompilerGenerated]
	private void set_HudContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_HudNoScaleContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_IdLabel(TextLabel<String, Int32, String> value) { }

	[CompilerGenerated]
	private void set_NoScaleCanvasScalier(CanvasScaler value) { }

	[CompilerGenerated]
	private void set_NotificationHudContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_NotificationPopupContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_RectCanvas(RectTransform value) { }

	[CompilerGenerated]
	private void set_SystemDialogContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_TopDialogContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_TopHudContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_UiCameraCanvasView(UiCameraCanvasView value) { }

}

