using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired.Utils;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000136 RID: 310
	[Serializable]
	public sealed class InputMapCategory : InputCategory
	{
		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x0001B20E File Offset: 0x0001940E
		// (set) Token: 0x06000D20 RID: 3360 RVA: 0x0001B216 File Offset: 0x00019416
		public bool checkConflictsWithAllCategories
		{
			get
			{
				return this._checkConflictsWithAllCategories;
			}
			internal set
			{
				this._checkConflictsWithAllCategories = value;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000D21 RID: 3361 RVA: 0x0001B21F File Offset: 0x0001941F
		public IList<int> checkConflictsCategoryIds
		{
			get
			{
				return this._checkConflictsCategoryIds_readOnly;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x0001B227 File Offset: 0x00019427
		internal List<int> LVnWxJNtpxlbfKhaKRltEKRpPcJA
		{
			get
			{
				return this._checkConflictsCategoryIds;
			}
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0001B22F File Offset: 0x0001942F
		public InputMapCategory()
		{
			this._checkConflictsCategoryIds = new List<int>();
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x0001B242 File Offset: 0x00019442
		public InputMapCategory(InputMapCategory A_1)
			: base(A_1)
		{
			this._checkConflictsWithAllCategories = A_1._checkConflictsWithAllCategories;
			this._checkConflictsCategoryIds = ListTools.ShallowCopy<int>(A_1._checkConflictsCategoryIds);
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0001B268 File Offset: 0x00019468
		internal void ghcFXaeluEzFoqotslqiBdlfTausB()
		{
			if (this._checkConflictsCategoryIds != null)
			{
				this._checkConflictsCategoryIds_readOnly = new ReadOnlyCollection<int>(this._checkConflictsCategoryIds);
			}
		}

		// Token: 0x04000856 RID: 2134
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _checkConflictsWithAllCategories;

		// Token: 0x04000857 RID: 2135
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<int> _checkConflictsCategoryIds;

		// Token: 0x04000858 RID: 2136
		private ReadOnlyCollection<int> _checkConflictsCategoryIds_readOnly;
	}
}
