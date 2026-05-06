using System;
using System.Diagnostics;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x0200020B RID: 523
	public static class FEditor_OneShotLog
	{
		// Token: 0x06000FE4 RID: 4068 RVA: 0x0002C994 File Offset: 0x0002AB94
		public static bool CanDrawLog(string id, int delayToNextCallInSeconds = 2147483647, int callLimitBeforeTimeMove = 1, int logSeparation = 0)
		{
			int id2 = Process.GetCurrentProcess().Id;
			if (PlayerPrefs.GetInt(id + "s", 0) != id2)
			{
				PlayerPrefs.SetInt(id + "s", id2);
				PlayerPrefs.SetString(id + "acc", DateTime.Now.ToBinary().ToString());
				PlayerPrefs.SetInt(id + "counter", 0);
				PlayerPrefs.SetInt(id + "sep", logSeparation);
				if (delayToNextCallInSeconds == 2147483647)
				{
					return true;
				}
			}
			else if (delayToNextCallInSeconds == 2147483647)
			{
				return false;
			}
			string @string = PlayerPrefs.GetString(id + "acc");
			int num = PlayerPrefs.GetInt(id + "counter");
			int num2 = PlayerPrefs.GetInt(id + "sep");
			long num3;
			if (long.TryParse(@string, out num3))
			{
				DateTime dateTime = DateTime.FromBinary(num3);
				if (DateTime.Now.Subtract(dateTime).TotalSeconds > (double)delayToNextCallInSeconds)
				{
					PlayerPrefs.SetInt(id + "counter", 0);
					num = 0;
					PlayerPrefs.SetString(id + "acc", DateTime.Now.ToBinary().ToString());
				}
				num2++;
				PlayerPrefs.SetInt(id + "sep", num2);
				if (num2 >= logSeparation)
				{
					num2 = 0;
					PlayerPrefs.SetInt(id + "sep", num2);
					num++;
					PlayerPrefs.SetInt(id + "counter", num);
					if (num - 1 < callLimitBeforeTimeMove)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0002CB17 File Offset: 0x0002AD17
		public static bool EditorCanDrawLog(string id, int delayToNextCallInSeconds = 2147483647, int callLimitBeforeTimeMove = 1, int logSeparation = 0)
		{
			return false;
		}
	}
}
