using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000137 RID: 311
	[Serializable]
	public sealed class InputLayout
	{
		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x0001B283 File Offset: 0x00019483
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x0001B28B File Offset: 0x0001948B
		public string name
		{
			get
			{
				return this._name;
			}
			internal set
			{
				this._name = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x0001B294 File Offset: 0x00019494
		// (set) Token: 0x06000D29 RID: 3369 RVA: 0x0001B29C File Offset: 0x0001949C
		public string descriptiveName
		{
			get
			{
				return this._descriptiveName;
			}
			internal set
			{
				this._descriptiveName = value;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x0001B2A5 File Offset: 0x000194A5
		// (set) Token: 0x06000D2B RID: 3371 RVA: 0x0001B2AD File Offset: 0x000194AD
		public int id
		{
			get
			{
				return this._id;
			}
			internal set
			{
				this._id = value;
			}
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x0001212C File Offset: 0x0001032C
		public InputLayout()
		{
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x0001B2B6 File Offset: 0x000194B6
		public InputLayout(InputLayout A_1)
		{
			this._name = A_1._name;
			this._descriptiveName = A_1._descriptiveName;
			this._id = A_1._id;
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0001B2E2 File Offset: 0x000194E2
		public InputLayout Clone()
		{
			return new InputLayout(this);
		}

		// Token: 0x04000859 RID: 2137
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _name;

		// Token: 0x0400085A RID: 2138
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _descriptiveName;

		// Token: 0x0400085B RID: 2139
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int _id;
	}
}
