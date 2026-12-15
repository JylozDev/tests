namespace Game.Global.Settings;

public class ChangeBufferIntToEnum : IChangeBufferValue<TEnum>, IChangeBuffer
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public Action<TEnum> value; //Field offset: 0x0
		public ChangeBufferIntToEnum<TEnum> <>4__this; //Field offset: 0x0

		public <>c__DisplayClass1_0() { }

		internal void <add_OnValueSet>b__0(int val) { }

	}

	private static readonly Type _enumType; //Field offset: 0x0
	private static readonly Dictionary<Int32, TEnum> _valuesByInt; //Field offset: 0x0
	private readonly Dictionary<Action`1<TEnum>, Action`1<Int32>> _events; //Field offset: 0x0
	private readonly IChangeBufferValue<Int32> _intBuffer; //Field offset: 0x0

	public override event Action<TEnum> OnValueSet
	{
		 add { } //Length: 306
		 remove { } //Length: 154
	}

	public override TEnum CurrentValue
	{
		 get { } //Length: 110
	}

	public override bool IsDirty
	{
		 get { } //Length: 70
	}

	public override TEnum TemporaryValue
	{
		 get { } //Length: 110
		 set { } //Length: 95
	}

	private static ChangeBufferIntToEnum`1() { }

	public ChangeBufferIntToEnum`1(IChangeBufferValue<Int32> intBuffer) { }

	public override void add_OnValueSet(Action<TEnum> value) { }

	public override void Apply() { }

	private static Dictionary<Int32, TEnum> BuildValuesByInt() { }

	private TEnum Cast(int value) { }

	public override void Discard() { }

	public override TEnum get_CurrentValue() { }

	public override bool get_IsDirty() { }

	public override TEnum get_TemporaryValue() { }

	public override void remove_OnValueSet(Action<TEnum> value) { }

	public override void set_TemporaryValue(TEnum value) { }

	public override void SetTemporaryValueWithoutNotify(TEnum value) { }

}

