namespace Game.Battle.Markers.Markers3D.View;

public abstract class Marker3DView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[SerializeField]
	private MarkerTransformView <TransformView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private MarkerAlphaView <AlphaView>k__BackingField; //Field offset: 0x28

	public private MarkerAlphaView AlphaView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MarkerTransformView TransformView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected Marker3DView() { }

	[CompilerGenerated]
	public MarkerAlphaView get_AlphaView() { }

	[CompilerGenerated]
	public MarkerTransformView get_TransformView() { }

	protected abstract void ResetContent() { }

	public override void ResetOnDisposeContent() { }

	[CompilerGenerated]
	private void set_AlphaView(MarkerAlphaView value) { }

	[CompilerGenerated]
	private void set_TransformView(MarkerTransformView value) { }

}

