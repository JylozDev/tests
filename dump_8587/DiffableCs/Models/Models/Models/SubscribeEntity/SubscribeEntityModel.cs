namespace Models.Models.SubscribeEntity;

public class SubscribeEntityModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__0_0(int _) { }

	}

	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<Int32, Boolean> <PlayerFilter>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<Int32, Boolean> <ShouldCheckDistance>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPositionModel <PositionModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <StartSubscribeSqrDistance>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <StopSubscribeSqrDistance>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly bool <NeedRaycastOnStartSubscribe>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly HashSet<Int32> <Subscribers>k__BackingField; //Field offset: 0x40

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public bool NeedRaycastOnStartSubscribe
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<Int32, Boolean> PlayerFilter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPositionModel PositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<Int32, Boolean> ShouldCheckDistance
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float StartSubscribeSqrDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float StopSubscribeSqrDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public HashSet<Int32> Subscribers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SubscribeEntityModel(int id, Func<Int32, Boolean> playerFilter, IPositionModel positionModel, IInteractEntityModel interactEntityModel, float startDistance, float offset, bool needRaycastOnStartSubscribe = true, Func<Int32, Boolean> shouldCheckDistance = null) { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public bool get_NeedRaycastOnStartSubscribe() { }

	[CompilerGenerated]
	public Func<Int32, Boolean> get_PlayerFilter() { }

	[CompilerGenerated]
	public IPositionModel get_PositionModel() { }

	[CompilerGenerated]
	public Func<Int32, Boolean> get_ShouldCheckDistance() { }

	[CompilerGenerated]
	public float get_StartSubscribeSqrDistance() { }

	[CompilerGenerated]
	public float get_StopSubscribeSqrDistance() { }

	[CompilerGenerated]
	public HashSet<Int32> get_Subscribers() { }

}

