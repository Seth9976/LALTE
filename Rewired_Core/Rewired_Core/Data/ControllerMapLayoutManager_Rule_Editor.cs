using System;
using System.Collections.Generic;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.Interfaces;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x020002A8 RID: 680
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[Preserve]
	[Serializable]
	public sealed class ControllerMapLayoutManager_Rule_Editor : IDeepCloneable
	{
		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x00025BE1 File Offset: 0x00023DE1
		// (set) Token: 0x06001DF9 RID: 7673 RVA: 0x00025BE9 File Offset: 0x00023DE9
		public string tag
		{
			get
			{
				return this._tag;
			}
			set
			{
				this._tag = value;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x00025BF2 File Offset: 0x00023DF2
		// (set) Token: 0x06001DFB RID: 7675 RVA: 0x00025BFA File Offset: 0x00023DFA
		public List<int> categoryIds
		{
			get
			{
				return this._categoryIds;
			}
			set
			{
				this._categoryIds = value;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x00025C03 File Offset: 0x00023E03
		// (set) Token: 0x06001DFD RID: 7677 RVA: 0x00025C0B File Offset: 0x00023E0B
		public int layoutId
		{
			get
			{
				return this._layoutId;
			}
			set
			{
				this._layoutId = value;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001DFE RID: 7678 RVA: 0x00025C14 File Offset: 0x00023E14
		// (set) Token: 0x06001DFF RID: 7679 RVA: 0x00025C1C File Offset: 0x00023E1C
		public ControllerSetSelector_Editor controllerSetSelector
		{
			get
			{
				return this._controllerSetSelector;
			}
			set
			{
				this._controllerSetSelector = value;
			}
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x00025C25 File Offset: 0x00023E25
		public ControllerMapLayoutManager_Rule_Editor()
		{
			this._categoryIds = new List<int>();
			this._layoutId = -1;
			this._controllerSetSelector = new ControllerSetSelector_Editor(ControllerSetSelector.Type.ControllerType);
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x0008B614 File Offset: 0x00089814
		public ControllerMapLayoutManager_Rule_Editor(ControllerMapLayoutManager_Rule_Editor A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("source");
			}
			this._tag = A_1._tag;
			this._categoryIds = ListTools.ShallowCopy<int>(A_1._categoryIds);
			this._layoutId = A_1._layoutId;
			this._controllerSetSelector = MiscTools.DeepClone<ControllerSetSelector_Editor>(A_1._controllerSetSelector);
		}

		// Token: 0x06001E02 RID: 7682 RVA: 0x00025C4B File Offset: 0x00023E4B
		internal ControllerMapLayoutManager.Rule ToRuntime()
		{
			return new ControllerMapLayoutManager.Rule(this._tag, (this._categoryIds != null) ? this._categoryIds.ToArray() : new int[0], this._layoutId, this._controllerSetSelector.VKKzSaTsfrEdjrdkGRROJUHSOjUp());
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x00025C84 File Offset: 0x00023E84
		object IDeepCloneable.DeepClone()
		{
			return new ControllerMapLayoutManager_Rule_Editor(this);
		}

		// Token: 0x040012C5 RID: 4805
		[Serialize]
		[SerializeField]
		private string _tag;

		// Token: 0x040012C6 RID: 4806
		[Serialize]
		[SerializeField]
		private List<int> _categoryIds;

		// Token: 0x040012C7 RID: 4807
		[SerializeField]
		[Serialize]
		private int _layoutId;

		// Token: 0x040012C8 RID: 4808
		[SerializeField]
		[Serialize]
		private ControllerSetSelector_Editor _controllerSetSelector;
	}
}
