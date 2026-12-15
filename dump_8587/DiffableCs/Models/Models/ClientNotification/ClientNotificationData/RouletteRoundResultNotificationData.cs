namespace Models.ClientNotification.ClientNotificationData;

public class RouletteRoundResultNotificationData : CompositeData, IPrimitiveData<RouletteRoundResult>, IData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<RouletteWinnerData> <>9__2_0; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"CharacterEntityId", "Reward"})]
		public static Func<RouletteWinnerData, ValueTuple`2<Int32, Int32>> <>9__4_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal RouletteWinnerData <.ctor>b__2_0() { }

		internal ValueTuple<Int32, Int32> <get_Value>b__4_0(RouletteWinnerData winner) { }

	}

	private readonly IPrimitiveData<Int32> _rouletteEntityId; //Field offset: 0x20
	private readonly ListData<RouletteWinnerData> _winners; //Field offset: 0x28

	public override RouletteRoundResult Value
	{
		 get { } //Length: 413
		 set { } //Length: 707
	}

	public RouletteRoundResultNotificationData() { }

	public override RouletteRoundResult get_Value() { }

	public override void set_Value(RouletteRoundResult value) { }

}

