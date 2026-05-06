using System;
using Rewired.Interfaces;
using Rewired.Internal;
using UnityEngine;

namespace Rewired.Dev.Tools
{
	// Token: 0x02000506 RID: 1286
	[AddComponentMenu("")]
	[RequireComponent(typeof(GUIText))]
	public sealed class UnityJoystickElementIdentifier : MonoBehaviour
	{
		// Token: 0x0600343E RID: 13374 RVA: 0x00036E30 File Offset: 0x00035030
		public void Awake()
		{
			this.bxXzZnMimdBgOebMygdpyLibbkTU = new ISRjdsIVwwOmsyIdQZPygQBSIDnW();
			this.bxXzZnMimdBgOebMygdpyLibbkTU.Initialize(GUIText.CreateLogger(base.gameObject));
		}

		// Token: 0x0600343F RID: 13375 RVA: 0x00036E53 File Offset: 0x00035053
		public void Start()
		{
			this.bxXzZnMimdBgOebMygdpyLibbkTU.Start();
		}

		// Token: 0x06003440 RID: 13376 RVA: 0x00036E60 File Offset: 0x00035060
		public void Update()
		{
			this.bxXzZnMimdBgOebMygdpyLibbkTU.Update();
		}

		// Token: 0x06003441 RID: 13377 RVA: 0x00036E6D File Offset: 0x0003506D
		public void OnDestroy()
		{
			this.bxXzZnMimdBgOebMygdpyLibbkTU.OnDestroy();
		}

		// Token: 0x04001D55 RID: 7509
		private IElementIdentifierTool bxXzZnMimdBgOebMygdpyLibbkTU;
	}
}
