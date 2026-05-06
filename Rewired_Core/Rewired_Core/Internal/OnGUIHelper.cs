using System;
using System.ComponentModel;
using UnityEngine;

namespace Rewired.Internal
{
	// Token: 0x02000434 RID: 1076
	[AddComponentMenu("")]
	[EditorBrowsable(1)]
	[Browsable(false)]
	[RequireComponent(typeof(InputManager_Base))]
	[ExecuteInEditMode]
	public class OnGUIHelper : MonoBehaviour
	{
		// Token: 0x06002AAC RID: 10924 RVA: 0x0002F0E0 File Offset: 0x0002D2E0
		[CustomObfuscation(rename = false)]
		private void Awake()
		{
			this.VZYIYEXtxwuCcbyIvjnMiefmaupr = base.GetComponent<InputManager_Base>();
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x0002F0EE File Offset: 0x0002D2EE
		[CustomObfuscation(rename = false)]
		private void OnGUI()
		{
			if (this.VZYIYEXtxwuCcbyIvjnMiefmaupr == null)
			{
				return;
			}
			this.VZYIYEXtxwuCcbyIvjnMiefmaupr.OnGUIUpdate();
		}

		// Token: 0x04001A4D RID: 6733
		private InputManager_Base VZYIYEXtxwuCcbyIvjnMiefmaupr;
	}
}
