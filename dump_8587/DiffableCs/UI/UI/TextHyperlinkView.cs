namespace UI;

[DefaultExecutionOrder(5)]
[RequireComponent(typeof(TMP_Text))]
public class TextHyperlinkView : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerMoveHandler, IPointerExitHandler
{
	[CompilerGenerated]
	private string <ClickedLink>k__BackingField; //Field offset: 0x20
	private TMP_Text _linkTMP; //Field offset: 0x28
	private UnderlineRenderer _externalRenderer; //Field offset: 0x30
	private UnderlineRenderer _innerRenderer; //Field offset: 0x38
	private PointerEventData _cachedPointer; //Field offset: 0x40
	private bool _isPointerInside; //Field offset: 0x48
	private int _currentLinkIndex; //Field offset: 0x4C

	public private string ClickedLink
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private UnderlineRenderer Renderer
	{
		private get { } //Length: 110
	}

	public TextHyperlinkView() { }

	private void Awake() { }

	private void DrawUnderline(TMP_LinkInfo linkInfo) { }

	[CompilerGenerated]
	public string get_ClickedLink() { }

	private UnderlineRenderer get_Renderer() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	[CompilerGenerated]
	private void set_ClickedLink(string value) { }

	public void SetRenderer(UnderlineRenderer underlineRenderer) { }

	private override void UnityEngine.EventSystems.IPointerClickHandler.OnPointerClick(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerEnterHandler.OnPointerEnter(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerExitHandler.OnPointerExit(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerMoveHandler.OnPointerMove(PointerEventData eventData) { }

	private void UpdateHighlight(PointerEventData eventData) { }

}

