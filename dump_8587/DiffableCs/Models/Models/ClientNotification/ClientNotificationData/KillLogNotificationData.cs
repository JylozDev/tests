namespace Models.ClientNotification.ClientNotificationData;

public class KillLogNotificationData : CompositeData, IPrimitiveData<KillLog>, IData
{
	private readonly IPrimitiveData<Int64> _targetPublicId; //Field offset: 0x20
	private readonly IPrimitiveData<Boolean> _targetIsDangerous; //Field offset: 0x28
	private readonly IPrimitiveData<String> _targetName; //Field offset: 0x30
	private readonly IPrimitiveData<String> _targetClanTag; //Field offset: 0x38
	private readonly IPrimitiveData<PlayerRoleDescription> _targetRole; //Field offset: 0x40
	private readonly IPrimitiveData<Int64> _actorPublicId; //Field offset: 0x48
	private readonly IPrimitiveData<Boolean> _actorIsDangerous; //Field offset: 0x50
	private readonly IPrimitiveData<String> _actorName; //Field offset: 0x58
	private readonly IPrimitiveData<String> _actorClanTag; //Field offset: 0x60
	private readonly IPrimitiveData<PlayerRoleDescription> _actorRole; //Field offset: 0x68
	private readonly IPrimitiveData<KillLogReasonDescription> _reason; //Field offset: 0x70
	private readonly IPrimitiveData<WeaponDescription> _weapon; //Field offset: 0x78
	private readonly IPrimitiveData<GrenadeDescription> _grenade; //Field offset: 0x80

	public override KillLog Value
	{
		 get { } //Length: 1129
		 set { } //Length: 1181
	}

	public KillLogNotificationData() { }

	public override KillLog get_Value() { }

	public override void set_Value(KillLog value) { }

}

