using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using Godot;

public static class Log
{
	public delegate bool PrintExceptionDelegate(Exception exception);

	public enum LogLevel
	{
		Info,
		Success,
		Warning,
		Error,
		Exception
	}

	public enum LogTimeMode
	{
		EngineTime,
		SystemTime,
		UtcTime
	}

	private const string DateFormat = "HH:mm:ss";

	private const string DateFormatMs = "HH:mm:ss:fff";

	public static LogTimeMode TimeMode = LogTimeMode.EngineTime;

	public static bool ShowFrameCount = false;

	public static bool CacheTimestampPerFrame = true;

	public static bool ShowMilliseconds = false;

	public static bool EnableExceptionHandler = true;

	public static bool BlockExceptionHandler = false;

	public static PrintExceptionDelegate ShouldPrintException;

	private static int _countedWarnings;

	private static int _countedErrors;

	private static string _cachedTimestamp;

	private static int _currentFrameCount = -1;

	private static int _lastFrameCount = -1;

	private static string _machinePrefix = string.Empty;

	public static int CountedWarnings => _countedWarnings;

	public static int CountedErrors => _countedErrors;

	public static void Setup()
	{
		if (EnableExceptionHandler)
		{
			AppDomain.CurrentDomain.FirstChanceException += OnException;
		}
	}

	private static void OnException(object sender, FirstChanceExceptionEventArgs e)
	{
		if (EnableExceptionHandler && !BlockExceptionHandler && e != null && (ShouldPrintException == null || ShouldPrintException(e.Exception)) && (!(e.Exception is OperationCanceledException) || !System.Environment.StackTrace.Contains("Analytics")))
		{
			GD.PushError(e.Exception.ToString());
		}
	}

	[Conditional("DEBUG")]
	[Conditional("INCLUDE_LOGGING")]
	public static void Info(object message, string labelName = null, [CallerFilePath] string file = null, [CallerLineNumber] int line = 0)
	{
		WriteToLog(message?.ToString(), LogLevel.Info, labelName, file, line);
	}

	[Conditional("DEBUG")]
	[Conditional("INCLUDE_LOGGING")]
	public static void Success(object message, string labelName = null, [CallerFilePath] string file = null, [CallerLineNumber] int line = 0)
	{
		WriteToLog(message?.ToString(), LogLevel.Success, labelName, file, line);
	}

	[Conditional("DEBUG")]
	[Conditional("INCLUDE_LOGGING")]
	[Conditional("INCLUDE_WARN_LOGGING")]
	public static void Warn(object message, string labelName = null, [CallerFilePath] string file = null, [CallerLineNumber] int line = 0)
	{
		WriteToLog(message?.ToString(), LogLevel.Warning, labelName, file, line);
	}

	[Conditional("DEBUG")]
	[Conditional("INCLUDE_LOGGING")]
	[Conditional("INCLUDE_ERROR_LOGGING")]
	public static void Error(object message, string labelName = null, [CallerFilePath] string file = null, [CallerLineNumber] int line = 0)
	{
		WriteToLog(message?.ToString(), LogLevel.Error, labelName, file, line);
	}

	[Conditional("DEBUG")]
	[Conditional("INCLUDE_LOGGING")]
	[Conditional("INCLUDE_EXCEPTION_LOGGING")]
	public static void Exception(Exception exception, string labelName = null, [CallerFilePath] string file = null, [CallerLineNumber] int line = 0)
	{
		WriteToLog(exception?.Message, LogLevel.Exception, labelName, file, line);
	}

	public static void Always(object message, LogLevel logLevel = LogLevel.Info, string labelName = null, [CallerFilePath] string file = null, [CallerLineNumber] int line = 0)
	{
		WriteToLog(message?.ToString(), logLevel, labelName, file, line);
	}

	public static void SetCustomMachineName(string machineName, string machineColor)
	{
		if (string.IsNullOrEmpty(machineName))
		{
			_machinePrefix = string.Empty;
			return;
		}
		_machinePrefix = $"[color={machineColor}][{machineName}][/color]";
	}

	private static void WriteToLog(string message, LogLevel logLevel, string labelName, string file, int line)
	{
		string value;
		try
		{
			_currentFrameCount = Engine.GetFramesDrawn();
			if (!CacheTimestampPerFrame || _currentFrameCount > _lastFrameCount)
			{
				value = (_cachedTimestamp = GetTimestamp());
				_lastFrameCount = _currentFrameCount;
			}
			else
			{
				value = _cachedTimestamp;
			}
		}
		catch
		{
			value = string.Empty;
		}
		string value2 = MakePrefix(file, line);
		string text = (string.IsNullOrEmpty(labelName) ? $"{_machinePrefix}[{value}][{logLevel}][{value2}] {message}" : $"{_machinePrefix}[{value}][{logLevel}][{labelName}][{value2}] {message}");
		switch (logLevel)
		{
		case LogLevel.Exception:
			_countedErrors++;
			GD.PrintRich("[color=red]" + text + "[/color]");
			if (!EnableExceptionHandler)
			{
				GD.PushError(message);
			}
			break;
		case LogLevel.Error:
			_countedErrors++;
			GD.PrintRich("[color=red]" + text + "[/color]");
			GD.PushError(message);
			break;
		case LogLevel.Warning:
			_countedWarnings++;
			GD.PrintRich("[color=yellow]" + text + "[/color]");
			GD.PushWarning(message);
			break;
		case LogLevel.Success:
			GD.PrintRich("[color=green]" + text + "[/color]");
			break;
		default:
			GD.PrintRich(text);
			break;
		}
	}

	private static string GetTimestamp()
	{
		string text = null;
		if (TimeMode == LogTimeMode.EngineTime)
		{
			text = ((!ShowMilliseconds) ? TimeFormatHelper.FormatSeconds(Time.GetTicksMsec() / 1000) : TimeFormatHelper.FormatMilliseconds(Time.GetTicksMsec()));
		}
		if (TimeMode == LogTimeMode.SystemTime)
		{
			if (ShowMilliseconds)
			{
				return DateTime.Now.ToString("HH:mm:ss:fff");
			}
			text = DateTime.Now.ToString("HH:mm:ss");
		}
		if (TimeMode == LogTimeMode.UtcTime)
		{
			text = DateTime.UtcNow.ToString("HH:mm:ss");
		}
		if (ShowFrameCount && !string.IsNullOrEmpty(text))
		{
			text = $"{text} F{_currentFrameCount}";
		}
		return text;
	}

	private static string MakePrefix(string file, int line)
	{
		string value = SafeFileName(file);
		return $"{value}:{line}";
	}

	private static string SafeFileName(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return "<unknown>";
		}
		try
		{
			return Path.GetFileNameWithoutExtension(path);
		}
		catch
		{
			return path;
		}
	}
}
