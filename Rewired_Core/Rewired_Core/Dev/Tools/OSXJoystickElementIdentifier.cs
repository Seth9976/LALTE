using System;
using Rewired.Interfaces;
using Rewired.Internal;
using UnityEngine;

namespace Rewired.Dev.Tools
{
	// Token: 0x02000504 RID: 1284
	[AddComponentMenu("")]
	[RequireComponent(typeof(GUIText))]
	public sealed class OSXJoystickElementIdentifier : MonoBehaviour
	{
		// Token: 0x06003432 RID: 13362 RVA: 0x000C35D0 File Offset: 0x000C17D0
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
			this.bxXzZnMimdBgOebMygdpyLibbkTU = RDHKzyNSrWkHHkaXhIYNmropmNTx.wvYFjyGcVIgEFtXRLtzNhkxBbQoGA("Rewired_OSX", "OSX") as IElementIdentifierTool;
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU == null)
			{
				Logger.LogError("OSX Tool could not be initialized! Make sure the correct platform mode is chosen in Unity's Build Settings.");
				return;
			}
			this.bxXzZnMimdBgOebMygdpyLibbkTU.Initialize(GUIText.CreateLogger(base.gameObject));
		}

		// Token: 0x06003433 RID: 13363 RVA: 0x00036DA4 File Offset: 0x00034FA4
		public void Start()
		{
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU != null)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU.Start();
			}
		}

		// Token: 0x06003434 RID: 13364 RVA: 0x00036DB9 File Offset: 0x00034FB9
		public void Update()
		{
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU != null)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU.Update();
			}
		}

		// Token: 0x06003435 RID: 13365 RVA: 0x00036DCE File Offset: 0x00034FCE
		public void OnDestroy()
		{
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU != null)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU.OnDestroy();
			}
			this.bxXzZnMimdBgOebMygdpyLibbkTU = null;
		}

		// Token: 0x06003436 RID: 13366 RVA: 0x000C3344 File Offset: 0x000C1544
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

		// Token: 0x04001D53 RID: 7507
		private IElementIdentifierTool bxXzZnMimdBgOebMygdpyLibbkTU;
	}
}
