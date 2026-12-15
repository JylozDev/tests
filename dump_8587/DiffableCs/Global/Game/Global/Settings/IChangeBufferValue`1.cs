namespace Game.Global.Settings;

public interface IChangeBufferValue : IChangeBuffer
{

	public event Action<TValue> OnValueSet
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public TValue CurrentValue
	{
		 get { } //Length: 0
	}

	public TValue TemporaryValue
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnValueSet(Action<TValue> value) { }

	public TValue get_CurrentValue() { }

	public TValue get_TemporaryValue() { }

	[CompilerGenerated]
	public void remove_OnValueSet(Action<TValue> value) { }

	public void set_TemporaryValue(TValue value) { }

	public void SetTemporaryValueWithoutNotify(TValue value) { }

}

