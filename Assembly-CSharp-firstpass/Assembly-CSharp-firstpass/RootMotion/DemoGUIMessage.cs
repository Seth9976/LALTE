using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000196 RID: 406
	public class DemoGUIMessage : MonoBehaviour
	{
		// Token: 0x06000ADB RID: 2779 RVA: 0x0000C0E6 File Offset: 0x0000A2E6
		private void OnGUI()
		{
			GUI.color = this.color;
			GUILayout.Label(this.text, Array.Empty<GUILayoutOption>());
			GUI.color = Color.white;
		}

		// Token: 0x04000794 RID: 1940
		public string text;

		// Token: 0x04000795 RID: 1941
		public Color color = Color.white;
	}
}
