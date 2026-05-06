using System;
using Rewired.Interfaces;
using Rewired.Internal;
using UnityEngine;

namespace Rewired.Dev.Tools
{
	// Token: 0x02000502 RID: 1282
	[RequireComponent(typeof(GUIText))]
	[AddComponentMenu("")]
	public sealed class DirectInputJoystickElementIdentifier : MonoBehaviour
	{
		// Token: 0x06003426 RID: 13350 RVA: 0x000C32C4 File Offset: 0x000C14C4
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
			this.bxXzZnMimdBgOebMygdpyLibbkTU = RDHKzyNSrWkHHkaXhIYNmropmNTx.wvYFjyGcVIgEFtXRLtzNhkxBbQoGA("Rewired_Windows", "DirectInput") as IElementIdentifierTool;
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU == null)
			{
				Logger.LogError("DirectInput Tool could not be initialized! Make sure the correct platform mode is chosen in Unity's Build Settings.");
				return;
			}
			this.bxXzZnMimdBgOebMygdpyLibbkTU.Initialize(GUIText.CreateLogger(base.gameObject));
		}

		// Token: 0x06003427 RID: 13351 RVA: 0x00036D02 File Offset: 0x00034F02
		public void Start()
		{
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU != null)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU.Start();
			}
		}

		// Token: 0x06003428 RID: 13352 RVA: 0x00036D17 File Offset: 0x00034F17
		public void Update()
		{
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU != null)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU.Update();
			}
		}

		// Token: 0x06003429 RID: 13353 RVA: 0x00036D2C File Offset: 0x00034F2C
		public void OnDestroy()
		{
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU != null)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU.OnDestroy();
			}
			this.bxXzZnMimdBgOebMygdpyLibbkTU = null;
		}

		// Token: 0x0600342A RID: 13354 RVA: 0x000C3344 File Offset: 0x000C1544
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

		// Token: 0x04001D51 RID: 7505
		private IElementIdentifierTool bxXzZnMimdBgOebMygdpyLibbkTU;
	}
}
