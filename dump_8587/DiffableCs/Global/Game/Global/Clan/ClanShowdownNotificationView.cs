namespace Game.Global.Clan;

public class ClanShowdownNotificationView : MonoBehaviour, INotificationView
{
	[SerializeField]
	private Animation _animation; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TMP_Text <TeamCapacityLabel>k__BackingField; //Field offset: 0x28

	public override bool IsActive
	{
		 get { } //Length: 29
	}

	public private TMP_Text TeamCapacityLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanShowdownNotificationView() { }

	public override bool get_IsActive() { }

	[CompilerGenerated]
	public TMP_Text get_TeamCapacityLabel() { }

	private void OnDisable() { }

	public void Play() { }

	public override void Reset() { }

	[CompilerGenerated]
	private void set_TeamCapacityLabel(TMP_Text value) { }

	private void Update() { }

}

