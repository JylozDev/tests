namespace Models.Models.TimeEffectsModel;

[DefaultMember("Item")]
public interface ITimeEffectsModel : IEnumerable<TimeEffectModel>, IEnumerable
{

	public bool HasActiveEffects
	{
		 get { } //Length: 0
	}

	public TimeEffectModel Item
	{
		 get { } //Length: 0
	}

	public bool get_HasActiveEffects() { }

	public TimeEffectModel get_Item(TimeEffectTypeDescription description) { }

	public void Start(TimeEffectDescription effect, long now) { }

	public void Stop(TimeEffectModel model) { }

	public void StopAll() { }

	public void Tick(TimeEffectModel model) { }

	public bool TryGetNearestActiveEffect(out TimeEffectModel model) { }

}

