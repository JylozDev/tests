namespace Game.Battle.Prediction.References;

public static class DeadReckoningSettings
{
	public const long ErrorCorrectionTime = 250; //Field offset: 0x0
	public const float SmallErrorCorrectionSpeed = 0,4; //Field offset: 0x0
	public const float MediumWithCollisionErrorCorrectionSpeed = 0,1; //Field offset: 0x0
	public const float PositionMediumErrorRangeMin = 0,3; //Field offset: 0x0
	public const float PositionMediumErrorRangeMax = 5; //Field offset: 0x0
	public const float PositionMediumErrorRangeMinSqr = 0,09; //Field offset: 0x0
	public const float PositionMediumErrorRangeMaxSqr = 25; //Field offset: 0x0
	public const float RotationMediumErrorRangeMin = 0,3; //Field offset: 0x0
	public const float RotationMediumErrorRangeMax = 1,8; //Field offset: 0x0
	public const float LinearVelocityMediumErrorRangeMin = 5; //Field offset: 0x0
	public const float LinearVelocityMediumErrorRangeMinSqr = 25; //Field offset: 0x0
	public const float AngularVelocityMediumErrorRangeMin = 0,5; //Field offset: 0x0
	public const float AngularVelocityMediumErrorRangeMinSqr = 0,25; //Field offset: 0x0
	public const float ExtrapolationSmallErrorCorrectionSpeed = 0,7; //Field offset: 0x0

}

