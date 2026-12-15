namespace Models.Models.BattleCharacterAnimator;

public class BattleCharacterAnimatorModel
{
	private readonly IPrimitiveData<BattleCharacterAnimatorStateDescription> _state; //Field offset: 0x10
	private readonly IPrimitiveData<BlendTreeMotionTime> _lastMotionTime; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _nativeMotionTimeLastUpdateTs; //Field offset: 0x20
	private readonly IPrimitiveData<Int64> _nativeMotionTimeDuration; //Field offset: 0x28
	private readonly IPrimitiveData<Int32> _nativeMotionTimeValueQuantized; //Field offset: 0x30
	private readonly QuantizeModel _nativeMotionTimeValueQuantize; //Field offset: 0x38

	public BlendTreeMotionTime LastMotionTime
	{
		 get { } //Length: 181
	}

	public long NativeMotionTimeDuration
	{
		 get { } //Length: 70
	}

	public long NativeMotionTimeLastUpdateTs
	{
		 get { } //Length: 70
	}

	public float NativeMotionTimeValue
	{
		 get { } //Length: 101
	}

	public BattleCharacterAnimatorStateDescription State
	{
		 get { } //Length: 181
	}

	public BattleCharacterAnimatorModel(IPrimitiveData<BattleCharacterAnimatorStateDescription> state, IPrimitiveData<BlendTreeMotionTime> lastMotionTime, IPrimitiveData<Int64> nativeMotionTimeLastUpdateTs, IPrimitiveData<Int64> nativeMotionTimeDuration, IPrimitiveData<Int32> nativeMotionTimeValueQuantized) { }

	public void ConvertNativeMotionTimeValueToDiscrete(float value, out float discreteValue, out int quantizedValue) { }

	public BlendTreeMotionTime get_LastMotionTime() { }

	public long get_NativeMotionTimeDuration() { }

	public long get_NativeMotionTimeLastUpdateTs() { }

	public float get_NativeMotionTimeValue() { }

	public BattleCharacterAnimatorStateDescription get_State() { }

	public void ResetOnRespawn() { }

	public void Update(BattleCharacterAnimatorStateDescription state, BlendTreeMotionTime lastMotionTime, long nativeMotionTimeLastUpdateTs, long nativeMotionTimeDuration, int nativeMotionTimeValueQuantized) { }

}

