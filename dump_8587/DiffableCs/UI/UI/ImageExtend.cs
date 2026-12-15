namespace UI;

[ExecuteAlways]
public class ImageExtend : Image
{
	internal enum Options : int
	{
		None = 0,
		NativeSize = 1,
		NativeSizeShrinkToParent = 2,
	}

	public Options SizeOptions; //Field offset: 0x120
	private Nullable<Boolean> _enabled; //Field offset: 0x124

	public bool Enabled
	{
		 get { } //Length: 154
		 set { } //Length: 165
	}

	public ImageExtend() { }

	public bool get_Enabled() { }

	protected virtual void OnEnable() { }

	private void ResolveSize() { }

	public void set_Enabled(bool value) { }

	private void SetNativeSizeShrinkToParent() { }

	public void SetSprite(Sprite value) { }

}

