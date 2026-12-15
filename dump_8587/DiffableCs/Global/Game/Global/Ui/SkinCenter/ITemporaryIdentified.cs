namespace Game.Global.UI.SkinCenter;

public interface ITemporaryIdentified : IIdentified
{

	public bool HasChanges
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string LastCanApplyId
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string OriginalId
	{
		 get { } //Length: 0
	}

	public void ClearNewlyUnlockedFor(string id) { }

	public bool get_HasChanges() { }

	public string get_Id() { }

	public string get_LastCanApplyId() { }

	public string get_OriginalId() { }

	public int GetCryptoPriceToBuy() { }

	public int GetImprisonmentYearsRequired(string id) { }

	public int GetNewlyUnlockedCount() { }

	public int GetNewlyUnlockedCountFor(string id) { }

	public ValueTuple<Int32, Int32> GetParts(string id) { }

	public bool IsOwned(string id) { }

	public void set_Id(string value) { }

	public void set_LastCanApplyId(string value) { }

	public bool TryGetAchievementRequired(string id, out AchievementDescription achievementDescription) { }

	public bool TryGetItem(string id, out IEnumItem item) { }

}

