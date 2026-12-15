namespace UI;

public class ContentSizeFitterWithBind : ContentSizeFitter
{
	[SerializeField]
	private RectTransform _bindRectTransform; //Field offset: 0x38
	private RectTransform _rectTransform; //Field offset: 0x40

	public ContentSizeFitterWithBind() { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

	private void UpdateBind() { }

}

