namespace Game.Battle.Prediction.References;

public enum DeadReckoningStateType : int
{
	NotInitialized = 0,
	Default = 1,
	Error = 2,
	ErrorWithCollision = 3,
	Warp = 4,
}

