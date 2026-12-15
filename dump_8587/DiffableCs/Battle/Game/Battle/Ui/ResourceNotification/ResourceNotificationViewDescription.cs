namespace Game.Battle.Ui.ResourceNotification;

[CreateAssetMenu(fileName = "ResourceNotificationViewDescription", menuName = "ScriptableObjects/ViewDescription/ResourceNotificationViewDescription", order = 1)]
public class ResourceNotificationViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private int <MaxCount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private float <ItemHeight>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private long <LifeTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private long <SpawnMessageDelay>k__BackingField; //Field offset: 0x28

	public float BottomPoint
	{
		 get { } //Length: 21
	}

	public private float ItemHeight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private long LifeTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private int MaxCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public float MoveSpeed
	{
		 get { } //Length: 27
	}

	public private long SpawnMessageDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public ResourceNotificationViewDescription() { }

	public float get_BottomPoint() { }

	[CompilerGenerated]
	public float get_ItemHeight() { }

	[CompilerGenerated]
	public long get_LifeTime() { }

	[CompilerGenerated]
	public int get_MaxCount() { }

	public float get_MoveSpeed() { }

	[CompilerGenerated]
	public long get_SpawnMessageDelay() { }

	public float GetSlotY(float topY, int index) { }

	[CompilerGenerated]
	private void set_ItemHeight(float value) { }

	[CompilerGenerated]
	private void set_LifeTime(long value) { }

	[CompilerGenerated]
	private void set_MaxCount(int value) { }

	[CompilerGenerated]
	private void set_SpawnMessageDelay(long value) { }

}

