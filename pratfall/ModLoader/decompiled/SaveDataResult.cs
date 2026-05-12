public enum SaveDataResult
{
	Success = 0,
	GenericError = 2,
	CorruptedFile = 3,
	UserNotSignedIn = 4,
	NotInitialized = 5,
	NoSpace = 6,
	GDKCreateConnectedStorageFailed = 100,
	GDKWriteToStorageFailed = 101,
	GDKInvalidMetaData = 102
}
