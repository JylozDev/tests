namespace UI;

[AddComponentMenu("Layout/Wrap Layout Group")]
[ExecuteAlways]
public class WrapLayoutGroup : LayoutGroup
{
	[SerializeField]
	private Vector2 _spacing; //Field offset: 0x60
	private readonly List<Single> _rowHeights; //Field offset: 0x68
	private readonly List<Int32> _rowChildCount; //Field offset: 0x70

	public WrapLayoutGroup() { }

	public virtual void CalculateLayoutInputVertical() { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

}

