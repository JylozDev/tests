namespace Models.Models.BlindedState;

public class BlindedStateModel
{
	private readonly IPrimitiveModel<BlindedEffectDescription> _blindedEffect; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _lastBlindedStateStartTickIndex; //Field offset: 0x18

	public BlindedEffectDescription BlindedEffect
	{
		 get { } //Length: 70
	}

	public bool IsBlinded
	{
		 get { } //Length: 77
	}

	public long LastBlindedStateStartTickIndex
	{
		 get { } //Length: 70
	}

	public BlindedStateModel(IPrimitiveModel<BlindedEffectDescription> blindedEffect, IPrimitiveData<Int64> lastBlindedStateStartTickIndex) { }

	public void ClearBlindedState() { }

	public BlindedEffectDescription get_BlindedEffect() { }

	public bool get_IsBlinded() { }

	public long get_LastBlindedStateStartTickIndex() { }

	public void SetBlindedState(long tickIndex, BlindedEffectDescription blindedEffect) { }

	public bool TryCalculateElapsedTime(long tickIndex, long tickPeriod, out long elapsedTime) { }

}

