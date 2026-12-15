namespace Game.Battle.EntityModel.CargoExchanger;

public class CargoExchangerTargetActions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public CargoExchangerTargetActions <>4__this; //Field offset: 0x10
		public LocalizedString invalidNotification; //Field offset: 0x18
		public PersonalNotificationActionIds id; //Field offset: 0x20

		public <>c__DisplayClass14_0() { }

		internal void <Unavailable>g__ShowNotification|0() { }

	}

	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x18
	private readonly CargoExchangerDialogModel _cargoExchangerDialogModel; //Field offset: 0x20
	private readonly CargoExchangerEntityModel _cargoExchangerEntityModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _soundModel; //Field offset: 0x38
	private readonly GameObject _soundEmitter; //Field offset: 0x40
	private readonly CargoExchangerViewDescriptions _cargoExchangerViewDescriptions; //Field offset: 0x48
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x50
	[CompilerGenerated]
	private readonly TargetAction <Put>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ITargetAction <Open>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly TargetAction <Arrest>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly TargetAction <Take>k__BackingField; //Field offset: 0x70

	public TargetAction Arrest
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITargetAction Open
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction Put
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction Take
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangerTargetActions(CargoExchangerEntityModel cargoExchangerEntityModel, GameObject soundEmitter, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent) { }

	[CompilerGenerated]
	private void <OpenDialogCargoExchanger>g__ShowDialog|11_0() { }

	private void ArrestCargoOrMoney() { }

	private TargetAction CreateArrestCargoTargetAction(Action action, Action<LocalizedString, PersonalNotificationActionIds> invalidAction) { }

	private AvailableTargetAction CreateOpenCargoRoleTargetAction(Action action) { }

	private TargetAction CreatePutCargoTargetAction(Action validAction, Action<LocalizedString, PersonalNotificationActionIds> invalidAction, string pictogram) { }

	private TargetAction CreateTakeMoneyTargetAction(Action action, Action<LocalizedString, PersonalNotificationActionIds> invalidAction) { }

	[CompilerGenerated]
	public TargetAction get_Arrest() { }

	[CompilerGenerated]
	public ITargetAction get_Open() { }

	[CompilerGenerated]
	public TargetAction get_Put() { }

	[CompilerGenerated]
	public TargetAction get_Take() { }

	private void OpenDialogCargoExchanger() { }

	private void PutCargo() { }

	private void TakeMoney() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

