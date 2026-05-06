using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000036 RID: 54
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal struct TouchInfo
	{
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001FD RID: 509 RVA: 0x000128EB File Offset: 0x00010AEB
		// (set) Token: 0x060001FE RID: 510 RVA: 0x000128F3 File Offset: 0x00010AF3
		public bool isValid
		{
			get
			{
				return this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO;
			}
			internal set
			{
				this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001FF RID: 511 RVA: 0x000128FC File Offset: 0x00010AFC
		// (set) Token: 0x06000200 RID: 512 RVA: 0x00012904 File Offset: 0x00010B04
		public int touchId
		{
			get
			{
				return this.lMXCddQVJVgetHJNghNrNYymJRGT;
			}
			internal set
			{
				this.lMXCddQVJVgetHJNghNrNYymJRGT = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0001290D File Offset: 0x00010B0D
		// (set) Token: 0x06000202 RID: 514 RVA: 0x00012915 File Offset: 0x00010B15
		public Vector2 touchPos
		{
			get
			{
				return this.LWAgTxkQbWCEvjRXHtoFGxpKqlCHB;
			}
			internal set
			{
				this.LWAgTxkQbWCEvjRXHtoFGxpKqlCHB = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0001291E File Offset: 0x00010B1E
		// (set) Token: 0x06000204 RID: 516 RVA: 0x00012926 File Offset: 0x00010B26
		public Vector2 touchPosRaw
		{
			get
			{
				return this.tbwzNCtMVNINLsGQlXZalcibNZcP;
			}
			internal set
			{
				this.tbwzNCtMVNINLsGQlXZalcibNZcP = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0001292F File Offset: 0x00010B2F
		// (set) Token: 0x06000206 RID: 518 RVA: 0x00012937 File Offset: 0x00010B37
		public Vector2 deltaPos
		{
			get
			{
				return this.hdrWVSmtRCuJXuKNgHNuaUAUjgyp;
			}
			internal set
			{
				this.hdrWVSmtRCuJXuKNgHNuaUAUjgyp = value;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000207 RID: 519 RVA: 0x00012940 File Offset: 0x00010B40
		// (set) Token: 0x06000208 RID: 520 RVA: 0x00012948 File Offset: 0x00010B48
		public Vector2 deltaPosRaw
		{
			get
			{
				return this.rZECDGIWNJDVONDgYkFCVBfyCKfh;
			}
			internal set
			{
				this.rZECDGIWNJDVONDgYkFCVBfyCKfh = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000209 RID: 521 RVA: 0x00012951 File Offset: 0x00010B51
		// (set) Token: 0x0600020A RID: 522 RVA: 0x00012959 File Offset: 0x00010B59
		public float deltaTime
		{
			get
			{
				return this.vmQQEFoQZrLeEimMjXrWZuMjEWtk;
			}
			internal set
			{
				this.vmQQEFoQZrLeEimMjXrWZuMjEWtk = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00012962 File Offset: 0x00010B62
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0001296A File Offset: 0x00010B6A
		public int tapCount
		{
			get
			{
				return this.vEkILBKPhVdWfLfNXNkdrpipKzjs;
			}
			internal set
			{
				this.vEkILBKPhVdWfLfNXNkdrpipKzjs = value;
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00012973 File Offset: 0x00010B73
		internal TouchInfo(bool A_1, int A_2, Vector2 A_3, Vector2 A_4, Vector2 A_5, Vector2 A_6, float A_7, int A_8)
		{
			this.DqWoyzIwBMtIYTOxEaWpZvaxBqqO = A_1;
			this.lMXCddQVJVgetHJNghNrNYymJRGT = A_2;
			this.LWAgTxkQbWCEvjRXHtoFGxpKqlCHB = A_3;
			this.tbwzNCtMVNINLsGQlXZalcibNZcP = A_4;
			this.hdrWVSmtRCuJXuKNgHNuaUAUjgyp = A_5;
			this.rZECDGIWNJDVONDgYkFCVBfyCKfh = A_6;
			this.vmQQEFoQZrLeEimMjXrWZuMjEWtk = A_7;
			this.vEkILBKPhVdWfLfNXNkdrpipKzjs = A_8;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0003A5BC File Offset: 0x000387BC
		internal static TouchInfo Invalid
		{
			get
			{
				return new TouchInfo
				{
					DqWoyzIwBMtIYTOxEaWpZvaxBqqO = false
				};
			}
		}

		// Token: 0x040000EA RID: 234
		private bool DqWoyzIwBMtIYTOxEaWpZvaxBqqO;

		// Token: 0x040000EB RID: 235
		private int lMXCddQVJVgetHJNghNrNYymJRGT;

		// Token: 0x040000EC RID: 236
		private Vector2 LWAgTxkQbWCEvjRXHtoFGxpKqlCHB;

		// Token: 0x040000ED RID: 237
		private Vector2 tbwzNCtMVNINLsGQlXZalcibNZcP;

		// Token: 0x040000EE RID: 238
		private Vector2 hdrWVSmtRCuJXuKNgHNuaUAUjgyp;

		// Token: 0x040000EF RID: 239
		private Vector2 rZECDGIWNJDVONDgYkFCVBfyCKfh;

		// Token: 0x040000F0 RID: 240
		private float vmQQEFoQZrLeEimMjXrWZuMjEWtk;

		// Token: 0x040000F1 RID: 241
		private int vEkILBKPhVdWfLfNXNkdrpipKzjs;
	}
}
