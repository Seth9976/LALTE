using System;
using System.Collections.Generic;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.Interfaces;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x020002A6 RID: 678
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[Preserve]
	[Serializable]
	public sealed class ControllerMapEnabler_Rule_Editor : IDeepCloneable
	{
		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001DDE RID: 7646 RVA: 0x00025AF4 File Offset: 0x00023CF4
		// (set) Token: 0x06001DDF RID: 7647 RVA: 0x00025AFC File Offset: 0x00023CFC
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

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001DE0 RID: 7648 RVA: 0x00025B05 File Offset: 0x00023D05
		// (set) Token: 0x06001DE1 RID: 7649 RVA: 0x00025B0D File Offset: 0x00023D0D
		public bool enable
		{
			get
			{
				return this._enable;
			}
			set
			{
				this._enable = value;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001DE2 RID: 7650 RVA: 0x00025B16 File Offset: 0x00023D16
		// (set) Token: 0x06001DE3 RID: 7651 RVA: 0x00025B1E File Offset: 0x00023D1E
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

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001DE4 RID: 7652 RVA: 0x00025B27 File Offset: 0x00023D27
		// (set) Token: 0x06001DE5 RID: 7653 RVA: 0x00025B2F File Offset: 0x00023D2F
		public List<int> layoutIds
		{
			get
			{
				return this._layoutIds;
			}
			set
			{
				this._layoutIds = value;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001DE6 RID: 7654 RVA: 0x00025B38 File Offset: 0x00023D38
		// (set) Token: 0x06001DE7 RID: 7655 RVA: 0x00025B40 File Offset: 0x00023D40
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

		// Token: 0x06001DE8 RID: 7656 RVA: 0x00025B49 File Offset: 0x00023D49
		public ControllerMapEnabler_Rule_Editor()
		{
			this._enable = true;
			this._categoryIds = new List<int>();
			this._layoutIds = new List<int>();
			this._controllerSetSelector = new ControllerSetSelector_Editor(ControllerSetSelector.Type.ControllerType);
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x0008B48C File Offset: 0x0008968C
		public ControllerMapEnabler_Rule_Editor(ControllerMapEnabler_Rule_Editor A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("source");
			}
			this._tag = A_1._tag;
			this._enable = A_1._enable;
			this._categoryIds = ListTools.ShallowCopy<int>(A_1._categoryIds);
			this._layoutIds = ListTools.ShallowCopy<int>(A_1._layoutIds);
			this._controllerSetSelector = MiscTools.DeepClone<ControllerSetSelector_Editor>(A_1._controllerSetSelector);
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x0008B4F8 File Offset: 0x000896F8
		internal ControllerMapEnabler.Rule ToRuntime()
		{
			return new ControllerMapEnabler.Rule(this._tag, this._enable, (this._categoryIds != null) ? this._categoryIds.ToArray() : new int[0], (this._layoutIds != null) ? this._layoutIds.ToArray() : new int[0], this._controllerSetSelector.VKKzSaTsfrEdjrdkGRROJUHSOjUp());
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x00025B7A File Offset: 0x00023D7A
		object IDeepCloneable.DeepClone()
		{
			return new ControllerMapEnabler_Rule_Editor(this);
		}

		// Token: 0x040012BC RID: 4796
		[Serialize]
		[SerializeField]
		private string _tag;

		// Token: 0x040012BD RID: 4797
		[SerializeField]
		[Serialize]
		private bool _enable;

		// Token: 0x040012BE RID: 4798
		[SerializeField]
		[Serialize]
		private List<int> _categoryIds;

		// Token: 0x040012BF RID: 4799
		[Serialize]
		[SerializeField]
		private List<int> _layoutIds;

		// Token: 0x040012C0 RID: 4800
		[Serialize]
		[SerializeField]
		private ControllerSetSelector_Editor _controllerSetSelector;
	}
}
