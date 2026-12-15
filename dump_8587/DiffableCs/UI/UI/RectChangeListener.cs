namespace UI;

public class RectChangeListener : UIBehaviour
{
	[CompilerGenerated]
	private Action RectChanged; //Field offset: 0x20

	public event Action RectChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public RectChangeListener() { }

	[CompilerGenerated]
	public void add_RectChanged(Action value) { }

	protected virtual void OnRectTransformDimensionsChange() { }

	[CompilerGenerated]
	public void remove_RectChanged(Action value) { }

}

