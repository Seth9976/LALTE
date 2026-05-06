using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rewired.Utils
{
	// Token: 0x0200045A RID: 1114
	public static class GUITools
	{
		// Token: 0x06002C24 RID: 11300 RVA: 0x000AB560 File Offset: 0x000A9760
		public static GUIContent[] ToGUIContentArray(string[] items)
		{
			if (items == null)
			{
				return null;
			}
			GUIContent[] array = new GUIContent[items.Length];
			for (int i = 0; i < items.Length; i++)
			{
				array[i] = new GUIContent(items[i]);
			}
			return array;
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x000AB598 File Offset: 0x000A9798
		public static GUIContent[] ToGUIContentArray(IList<string> items)
		{
			if (items == null)
			{
				return null;
			}
			GUIContent[] array = new GUIContent[items.Count];
			for (int i = 0; i < items.Count; i++)
			{
				array[i] = new GUIContent(items[i]);
			}
			return array;
		}
	}
}
