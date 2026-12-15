namespace Game.Locations;

[RequireComponent(typeof(Collider))]
public class HidingObjectView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private bool <RequiresCrouch>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private bool <ProvidesOutsideVision>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	[SerializeField]
	private bool <IsDynamic>k__BackingField; //Field offset: 0x22
	private int _spatialStructId; //Field offset: 0x24

	public private bool IsDynamic
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool ProvidesOutsideVision
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool RequiresCrouch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public HidingObjectView() { }

	[CompilerGenerated]
	public bool get_IsDynamic() { }

	[CompilerGenerated]
	public bool get_ProvidesOutsideVision() { }

	[CompilerGenerated]
	public bool get_RequiresCrouch() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_IsDynamic(bool value) { }

	[CompilerGenerated]
	private void set_ProvidesOutsideVision(bool value) { }

	[CompilerGenerated]
	private void set_RequiresCrouch(bool value) { }

	private void Update() { }

}

