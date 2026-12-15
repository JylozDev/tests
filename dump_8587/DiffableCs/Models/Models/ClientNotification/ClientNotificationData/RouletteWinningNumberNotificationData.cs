namespace Models.ClientNotification.ClientNotificationData;

public class RouletteWinningNumberNotificationData : CompositeData, IPrimitiveData<RouletteWinningNumber>, IData
{
	private readonly IPrimitiveData<Int32> _rouletteEntityId; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _winningNumber; //Field offset: 0x28

	public override RouletteWinningNumber Value
	{
		 get { } //Length: 164
		 set { } //Length: 149
	}

	public RouletteWinningNumberNotificationData() { }

	public override RouletteWinningNumber get_Value() { }

	public override void set_Value(RouletteWinningNumber value) { }

}

