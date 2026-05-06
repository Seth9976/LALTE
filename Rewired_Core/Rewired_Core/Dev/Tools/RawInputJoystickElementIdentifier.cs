using System;
using Rewired.Interfaces;
using Rewired.Internal;
using UnityEngine;

namespace Rewired.Dev.Tools
{
	// Token: 0x02000505 RID: 1285
	[RequireComponent(typeof(GUIText))]
	[AddComponentMenu("")]
	public sealed class RawInputJoystickElementIdentifier : MonoBehaviour
	{
		// Token: 0x06003438 RID: 13368 RVA: 0x000C3650 File Offset: 0x000C1850
		public void Awake()
		{
			if (!this.nqixxEulvbonKhaoZavoOmfmjhMO())
			{
				return;
			}
			if (base.transform.position != Vector3.zero)
			{
				base.transform.position = Vector3.zero;
			}
			this.bxXzZnMimdBgOebMygdpyLibbkTU = RDHKzyNSrWkHHkaXhIYNmropmNTx.wvYFjyGcVIgEFtXRLtzNhkxBbQoGA("Rewired_Windows", "RawInput") as IElementIdentifierTool;
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU == null)
			{
				Logger.LogError("RawInput Tool could not be initialized! Make sure the correct platform mode is chosen in Unity's Build Settings.");
				return;
			}
			this.bxXzZnMimdBgOebMygdpyLibbkTU.Initialize(GUIText.CreateLogger(base.gameObject));
		}

		// Token: 0x06003439 RID: 13369 RVA: 0x00036DEA File Offset: 0x00034FEA
		public void Start()
		{
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU != null)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU.Start();
			}
		}

		// Token: 0x0600343A RID: 13370 RVA: 0x00036DFF File Offset: 0x00034FFF
		public void Update()
		{
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU != null)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU.Update();
			}
		}

		// Token: 0x0600343B RID: 13371 RVA: 0x00036E14 File Offset: 0x00035014
		public void OnDestroy()
		{
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU != null)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU.OnDestroy();
			}
			this.bxXzZnMimdBgOebMygdpyLibbkTU = null;
		}

		// Token: 0x0600343C RID: 13372 RVA: 0x000C3344 File Offset: 0x000C1544
		private bool nqixxEulvbonKhaoZavoOmfmjhMO()
		{
			InputManager_Base[] array = (InputManager_Base[])Object.FindObjectsOfType(typeof(InputManager_Base));
			if (array == null || array.Length == 0)
			{
				Logger.LogError("No active Rewired Input Manager was found in the scene! You must create a Rewired Input Manager for the tool to function.");
				return false;
			}
			return true;
		}

		// Token: 0x04001D54 RID: 7508
		private IElementIdentifierTool bxXzZnMimdBgOebMygdpyLibbkTU;
	}
}
