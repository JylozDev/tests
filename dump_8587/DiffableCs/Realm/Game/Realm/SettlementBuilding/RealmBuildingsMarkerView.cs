namespace Game.Realm.SettlementBuilding;

public class RealmBuildingsMarkerView : MonoBehaviour
{
	private static int _BaseMap; //Field offset: 0x0
	private static int _BaseColor; //Field offset: 0x4
	[SerializeField]
	private MeshRenderer _renderer; //Field offset: 0x20
	[SerializeField]
	private ColorStyleViewDescription _style; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TweenGroup <DetailAnimation>k__BackingField; //Field offset: 0x30
	private Nullable<Boolean> _burned; //Field offset: 0x38

	public private TweenGroup DetailAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static RealmBuildingsMarkerView() { }

	public RealmBuildingsMarkerView() { }

	[CompilerGenerated]
	public TweenGroup get_DetailAnimation() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	private void set_DetailAnimation(TweenGroup value) { }

	public void SetBurned(bool burned) { }

	public void SetIcon(Texture icon) { }

}

