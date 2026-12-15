namespace Game.Global.UI;

[RequireComponent(typeof(Canvas))]
public class CanvasGraphicsRaycasterView : GraphicRaycaster
{
	private Canvas _canvas; //Field offset: 0x48

	public virtual int sortOrderPriority
	{
		 get { } //Length: 29
	}

	public CanvasGraphicsRaycasterView() { }

	protected virtual void Awake() { }

	public virtual int get_sortOrderPriority() { }

}

