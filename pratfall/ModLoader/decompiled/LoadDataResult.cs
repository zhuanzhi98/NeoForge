public enum LoadDataResult
{
	Success = 0,
	DataDoesNotExist = 1,
	GenericError = 2,
	CorruptedFile = 3,
	UserNotSignedIn = 4,
	NotInitialized = 5,
	NoSpace = 6,
	InvalidLoadMode = 7,
	GDKCreateConnectedStorageFailed = 100,
	GDKReadFromStorageFailed = 101
}
