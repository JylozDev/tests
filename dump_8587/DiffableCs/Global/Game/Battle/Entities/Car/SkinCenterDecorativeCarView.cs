namespace Game.Battle.Entities.Car;

[SelectionBase]
public class SkinCenterDecorativeCarView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[SerializeField]
	private CarMaterialView <CarMaterialView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CarHeadlightsView <CarHeadlightsView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Transform[] <RotatedDetails>k__BackingField; //Field offset: 0x30

	public private CarHeadlightsView CarHeadlightsView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CarMaterialView CarMaterialView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform[] RotatedDetails
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterDecorativeCarView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	[CompilerGenerated]
	public CarHeadlightsView get_CarHeadlightsView() { }

	[CompilerGenerated]
	public CarMaterialView get_CarMaterialView() { }

	[CompilerGenerated]
	public Transform[] get_RotatedDetails() { }

	[CompilerGenerated]
	private void set_CarHeadlightsView(CarHeadlightsView value) { }

	[CompilerGenerated]
	private void set_CarMaterialView(CarMaterialView value) { }

	[CompilerGenerated]
	private void set_RotatedDetails(Transform[] value) { }

}

