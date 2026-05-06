using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Rewired.Config;
using Rewired.Internal;
using Rewired.Platforms;
using Rewired.Utils;
using UnityEngine;

namespace Rewired
{
	// Token: 0x020000B4 RID: 180
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	internal static class Logger
	{
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x00016CC1 File Offset: 0x00014EC1
		private static List<string> screenLog
		{
			get
			{
				List<string> list;
				if ((list = Logger.__screenLog) == null)
				{
					list = (Logger.__screenLog = new List<string>());
				}
				return list;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00016CD7 File Offset: 0x00014ED7
		private static LogLevelFlags logLevel
		{
			get
			{
				if (!ReInput.isReady || ReInput.configVars == null)
				{
					return LogLevelFlags.Info | LogLevelFlags.Warning | LogLevelFlags.Error;
				}
				return ReInput.configVars.logLevel;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00016CF3 File Offset: 0x00014EF3
		// (set) Token: 0x060006DB RID: 1755 RVA: 0x000469F0 File Offset: 0x00044BF0
		public static bool logToScreen
		{
			get
			{
				return Logger._logToScreen;
			}
			set
			{
				if (value == Logger._logToScreen)
				{
					return;
				}
				if (value)
				{
					Logger._guiText = new GameObject("Screen Log").AddComponent<GUIText>();
					Logger._guiText.anchor = TextAnchor.LowerLeft;
				}
				else if (Logger._guiText != null)
				{
					Object.Destroy(Logger._guiText.gameObject);
				}
				Logger._logToScreen = value;
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00016CFA File Offset: 0x00014EFA
		public static void LogEditor(object msg)
		{
			Logger.LogEditor(msg, false);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00016D03 File Offset: 0x00014F03
		public static void LogEditor(object msg, bool requiredThreadSafety)
		{
			if (!requiredThreadSafety && !Application.isEditor)
			{
				return;
			}
			if (UnityTools.isInitialized && !UnityTools.isEditor)
			{
				return;
			}
			Logger.Log(msg, requiredThreadSafety);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00016D26 File Offset: 0x00014F26
		public static void LogWarningEditor(object msg)
		{
			Logger.LogWarningEditor(msg, false);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00016D2F File Offset: 0x00014F2F
		public static void LogWarningEditor(object msg, bool requiredThreadSafety)
		{
			if (!requiredThreadSafety && !Application.isEditor)
			{
				return;
			}
			if (UnityTools.isInitialized && !UnityTools.isEditor)
			{
				return;
			}
			Logger.LogWarning(msg, requiredThreadSafety);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00016D52 File Offset: 0x00014F52
		public static void LogErrorEditor(object msg)
		{
			Logger.LogErrorEditor(msg, false);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00016D5B File Offset: 0x00014F5B
		public static void LogErrorEditor(object msg, bool requiredThreadSafety)
		{
			if (!requiredThreadSafety && !Application.isEditor)
			{
				return;
			}
			if (UnityTools.isInitialized && !UnityTools.isEditor)
			{
				return;
			}
			Logger.LogError(msg, requiredThreadSafety);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00016D7E File Offset: 0x00014F7E
		public static void Log(object msg)
		{
			Logger.Log(msg, false);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00016D87 File Offset: 0x00014F87
		public static void Log(object msg, bool requiredThreadSafety)
		{
			if (!Logger.IsLoggingAllowed(LogLevel.Info))
			{
				return;
			}
			if (msg == null)
			{
				msg = string.Empty;
			}
			Logger.LogNow(msg, requiredThreadSafety);
			if (Logger._logToScreen)
			{
				Logger.LogToScreen(msg);
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00016DB0 File Offset: 0x00014FB0
		public static void LogWarning(object msg)
		{
			Logger.LogWarning(msg, false);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00046A4C File Offset: 0x00044C4C
		public static void LogWarning(object msg, bool requiredThreadSafety)
		{
			if (!Logger.IsLoggingAllowed(LogLevel.Warning))
			{
				return;
			}
			if (msg == null)
			{
				msg = string.Empty;
			}
			if (ReInput.isReady && !UnityTools.isEditor)
			{
				msg = "[WARNING] " + ((msg != null) ? msg.ToString() : null);
			}
			Logger.LogWarningNow(msg, requiredThreadSafety);
			if (Logger._logToScreen)
			{
				Logger.LogToScreen(msg);
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00016DB9 File Offset: 0x00014FB9
		public static void LogError(object msg)
		{
			Logger.LogError(msg, false);
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00046AA8 File Offset: 0x00044CA8
		public static void LogError(object msg, bool requiredThreadSafety)
		{
			if (!Logger.IsLoggingAllowed(LogLevel.Error))
			{
				return;
			}
			if (msg == null)
			{
				msg = string.Empty;
			}
			if (ReInput.isReady && !UnityTools.isEditor)
			{
				msg = "[ERROR] " + ((msg != null) ? msg.ToString() : null);
			}
			msg = ((msg != null) ? msg.ToString() : null) + "\n------- Rewired System Info -------\n";
			msg = ((msg != null) ? msg.ToString() : null) + "Unity version: " + UnityTools.unityVersionString + "\n";
			msg = ((msg != null) ? msg.ToString() : null) + "Rewired version: " + ReInput.programVersion + "\n";
			msg = ((msg != null) ? msg.ToString() : null) + "Platform: " + UnityTools.platform.ToString() + "\n";
			if (UnityTools.editorPlatform != EditorPlatform.None)
			{
				msg = ((msg != null) ? msg.ToString() : null) + "Editor Platform: " + UnityTools.editorPlatform.ToString() + "\n";
			}
			if (UnityTools.webplayerPlatform != WebplayerPlatform.None)
			{
				msg = ((msg != null) ? msg.ToString() : null) + "Webplayer Platform: " + UnityTools.webplayerPlatform.ToString() + "\n";
			}
			msg = ((msg != null) ? msg.ToString() : null) + "Using Unity input: " + ReInput.usingUnityInput.ToString() + "\n";
			if (ReInput.isReady && ReInput.UserData != null && ReInput.UserData.ConfigVars != null)
			{
				msg = ((msg != null) ? msg.ToString() : null) + ReInput.UserData.ConfigVars.GetDebugConfigSettings();
			}
			Logger.LogErrorNow(msg, requiredThreadSafety);
			if (Logger._logToScreen)
			{
				Logger.LogToScreen(msg);
			}
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00016DC2 File Offset: 0x00014FC2
		public static void LogException(Exception exception, object msg)
		{
			Logger.LogException(exception, msg, false);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00046C64 File Offset: 0x00044E64
		public static void LogException(Exception exception, object msg, bool requiredThreadSafety)
		{
			if (msg == null)
			{
				msg = string.Empty;
			}
			if (ReInput.isReady && !UnityTools.isEditor)
			{
				msg = "[EXCEPTION] " + ((msg != null) ? msg.ToString() : null);
			}
			msg = ((msg != null) ? msg.ToString() : null) + "\n------- Rewired System Info -------\n";
			msg = ((msg != null) ? msg.ToString() : null) + "Unity version: " + UnityTools.unityVersionString + "\n";
			msg = ((msg != null) ? msg.ToString() : null) + "Rewired version: " + ReInput.programVersion + "\n";
			msg = ((msg != null) ? msg.ToString() : null) + "Platform: " + UnityTools.platform.ToString() + "\n";
			if (UnityTools.editorPlatform != EditorPlatform.None)
			{
				msg = ((msg != null) ? msg.ToString() : null) + "Editor Platform: " + UnityTools.editorPlatform.ToString() + "\n";
			}
			if (UnityTools.webplayerPlatform != WebplayerPlatform.None)
			{
				msg = ((msg != null) ? msg.ToString() : null) + "Webplayer Platform: " + UnityTools.webplayerPlatform.ToString() + "\n";
			}
			msg = ((msg != null) ? msg.ToString() : null) + "Using Unity input: " + ReInput.usingUnityInput.ToString() + "\n";
			if (ReInput.isReady && ReInput.UserData != null && ReInput.UserData.ConfigVars != null)
			{
				msg = ((msg != null) ? msg.ToString() : null) + ReInput.UserData.ConfigVars.GetDebugConfigSettings();
			}
			Logger.LogExceptionNow(exception, msg, requiredThreadSafety);
			if (Logger._logToScreen)
			{
				Logger.LogToScreen(msg);
			}
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00016DCC File Offset: 0x00014FCC
		private static void LogNow(object msg, bool requireThreadSafety)
		{
			if (requireThreadSafety)
			{
				Debug.Log(Logger.FormatMessage(msg));
				return;
			}
			if (UnityTools.logToDebugLog)
			{
				Debug.unityLogger.Log("Rewired", msg);
				return;
			}
			Console.WriteLine(Logger.FormatMessage(msg));
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00016E00 File Offset: 0x00015000
		private static void LogWarningNow(object msg, bool requireThreadSafety)
		{
			if (requireThreadSafety)
			{
				Debug.LogWarning(Logger.FormatMessage(msg));
				return;
			}
			if (UnityTools.logToDebugLog)
			{
				Debug.unityLogger.LogWarning("Rewired", msg);
				return;
			}
			Console.WriteLine(Logger.FormatMessage(msg));
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00016E34 File Offset: 0x00015034
		private static void LogErrorNow(object msg, bool requireThreadSafety)
		{
			if (requireThreadSafety)
			{
				Debug.LogError(Logger.FormatMessage(msg));
				return;
			}
			if (UnityTools.logToDebugLog)
			{
				Debug.unityLogger.LogError("Rewired", msg);
				return;
			}
			Console.WriteLine(Logger.FormatMessage(msg));
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00046E18 File Offset: 0x00045018
		private static void LogExceptionNow(Exception exception, object msg, bool requireThreadSafety)
		{
			if (msg is string && string.IsNullOrEmpty((string)msg))
			{
				msg = null;
			}
			if (requireThreadSafety)
			{
				if (Logger.IsLoggingAllowed(LogLevel.Error) && msg != null)
				{
					Debug.LogError(Logger.FormatMessage(msg));
				}
				Debug.LogException(exception);
				return;
			}
			if (UnityTools.logToDebugLog)
			{
				if (Logger.IsLoggingAllowed(LogLevel.Error) && msg != null)
				{
					Debug.unityLogger.LogError("Rewired", msg);
				}
				Debug.unityLogger.LogException(exception);
				return;
			}
			if (Logger.IsLoggingAllowed(LogLevel.Error) && msg != null)
			{
				Console.WriteLine(Logger.FormatMessage(msg));
			}
			Console.WriteLine(exception.ToString());
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00046EAC File Offset: 0x000450AC
		private static bool IsLoggingAllowed(LogLevel logLevel)
		{
			switch (logLevel)
			{
			case LogLevel.Info:
				if ((Logger.logLevel & LogLevelFlags.Info) != LogLevelFlags.Off)
				{
					return true;
				}
				break;
			case LogLevel.Warning:
				if ((Logger.logLevel & LogLevelFlags.Warning) != LogLevelFlags.Off)
				{
					return true;
				}
				break;
			case LogLevel.Error:
				if ((Logger.logLevel & LogLevelFlags.Error) != LogLevelFlags.Off)
				{
					return true;
				}
				break;
			case LogLevel.Debug:
				if ((Logger.logLevel & LogLevelFlags.Debug) != LogLevelFlags.Off)
				{
					return true;
				}
				break;
			default:
				throw new NotImplementedException();
			}
			return false;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00046F04 File Offset: 0x00045104
		private static void LogToScreen(object msg)
		{
			if (msg == null)
			{
				return;
			}
			string text = msg.ToString();
			if (Regex.IsMatch(text, "(\r\n|\r|\n)"))
			{
				Regex.Replace(text, "(\r\n|\r|\n)", "\n");
				string[] array = text.Split(new char[] { '\n' });
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.IsNullOrEmpty(array[i]))
					{
						array[i] = array[i].Trim();
						if (!string.IsNullOrEmpty(array[i]))
						{
							Logger.screenLog.Add(array[i]);
						}
					}
				}
			}
			else
			{
				Logger.screenLog.Add(text);
			}
			int num = Logger.screenLog.Count - 50;
			if (num > 0)
			{
				Logger.screenLog.RemoveRange(0, num);
			}
			Logger._guiText.text = "";
			if (Logger.screenLog.Count > 0)
			{
				for (int j = 0; j < Logger.screenLog.Count; j++)
				{
					GUIText guiText = Logger._guiText;
					guiText.text = guiText.text + Logger.screenLog[j] + "\n";
				}
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00016E68 File Offset: 0x00015068
		[Conditional("LOG_INIT")]
		public static void LogInit(object o)
		{
			Logger.Log(o, true);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00016E71 File Offset: 0x00015071
		[Conditional("LOG_INIT")]
		public static void LogInitError(object o)
		{
			Logger.LogError(o, true);
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00016E7A File Offset: 0x0001507A
		[Conditional("LOG_INIT")]
		public static void LogInitWarning(object o)
		{
			Logger.LogWarning(o, true);
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00016E83 File Offset: 0x00015083
		[Conditional("LOG_VC")]
		public static void Log_VCTest(object o)
		{
			Logger.Log(o);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00016E68 File Offset: 0x00015068
		[Conditional("LOG_UPDATE")]
		public static void LogUpdate(object o)
		{
			Logger.Log(o, true);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00016E8B File Offset: 0x0001508B
		private static object FormatMessage(object o)
		{
			if (!(o is string))
			{
				return o;
			}
			if (string.IsNullOrEmpty((string)o))
			{
				return o;
			}
			return "Rewired: " + ((o != null) ? o.ToString() : null);
		}

		// Token: 0x04000410 RID: 1040
		private const int screenLogLength = 50;

		// Token: 0x04000411 RID: 1041
		private static List<string> __screenLog;

		// Token: 0x04000412 RID: 1042
		private static GUIText _guiText;

		// Token: 0x04000413 RID: 1043
		private static bool _logToScreen;
	}
}
