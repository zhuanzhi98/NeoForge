public enum DeleteDataResult
{
	Success = 0,
	NoData = 1,
	GenericError = 2,
	UserNotSignedIn = 3,
	NotInitialized = 4,
	GDKCreateConnectedStorageFailed = 100,
	GDKDeleteFromStorageFailed = 101
}
