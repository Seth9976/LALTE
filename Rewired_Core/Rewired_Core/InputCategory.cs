using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000135 RID: 309
	[Serializable]
	public class InputCategory
	{
		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x0001B1B9 File Offset: 0x000193B9
		// (set) Token: 0x06000D14 RID: 3348 RVA: 0x0001B1C1 File Offset: 0x000193C1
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

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x0001B1CA File Offset: 0x000193CA
		// (set) Token: 0x06000D16 RID: 3350 RVA: 0x0001B1D2 File Offset: 0x000193D2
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

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x0001B1DB File Offset: 0x000193DB
		// (set) Token: 0x06000D18 RID: 3352 RVA: 0x0001B1E3 File Offset: 0x000193E3
		public string tag
		{
			get
			{
				return this._tag;
			}
			internal set
			{
				this._tag = value;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x0001B1EC File Offset: 0x000193EC
		// (set) Token: 0x06000D1A RID: 3354 RVA: 0x0001B1F4 File Offset: 0x000193F4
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

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x0001B1FD File Offset: 0x000193FD
		// (set) Token: 0x06000D1C RID: 3356 RVA: 0x0001B205 File Offset: 0x00019405
		public bool userAssignable
		{
			get
			{
				return this._userAssignable;
			}
			internal set
			{
				this._userAssignable = value;
			}
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0001212C File Offset: 0x0001032C
		public InputCategory()
		{
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0005C0E4 File Offset: 0x0005A2E4
		public InputCategory(InputCategory A_1)
		{
			this._name = A_1._name;
			this._descriptiveName = A_1._descriptiveName;
			this._tag = A_1._tag;
			this._id = A_1._id;
			this._userAssignable = A_1._userAssignable;
		}

		// Token: 0x04000851 RID: 2129
		[SerializeField]
		[CustomObfuscation(rename = false)]
		protected string _name;

		// Token: 0x04000852 RID: 2130
		[SerializeField]
		[CustomObfuscation(rename = false)]
		protected string _descriptiveName;

		// Token: 0x04000853 RID: 2131
		[CustomObfuscation(rename = false)]
		[SerializeField]
		protected string _tag;

		// Token: 0x04000854 RID: 2132
		[CustomObfuscation(rename = false)]
		[SerializeField]
		protected int _id;

		// Token: 0x04000855 RID: 2133
		[CustomObfuscation(rename = false)]
		[SerializeField]
		protected bool _userAssignable;
	}
}
