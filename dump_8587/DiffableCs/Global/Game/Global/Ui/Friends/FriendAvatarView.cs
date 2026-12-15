namespace Game.Global.UI.Friends;

public class FriendAvatarView : MonoBehaviour
{
	[SerializeField]
	private Image _avatarPlug; //Field offset: 0x20
	[SerializeField]
	private RawImage _avatarRawImage; //Field offset: 0x28

	public FriendAvatarView() { }

	public void SetAvatar(Texture2D avatar) { }

}

