using System;
using System.Collections.Generic;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x020002A5 RID: 677
	[Preserve]
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[Serializable]
	public sealed class ControllerMapEnabler_RuleSet_Editor
	{
		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001DD2 RID: 7634 RVA: 0x00025A95 File Offset: 0x00023C95
		// (set) Token: 0x06001DD3 RID: 7635 RVA: 0x00025A9D File Offset: 0x00023C9D
		public int id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001DD4 RID: 7636 RVA: 0x00025AA6 File Offset: 0x00023CA6
		// (set) Token: 0x06001DD5 RID: 7637 RVA: 0x00025AAE File Offset: 0x00023CAE
		public string name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001DD6 RID: 7638 RVA: 0x00025AB7 File Offset: 0x00023CB7
		// (set) Token: 0x06001DD7 RID: 7639 RVA: 0x00025ABF File Offset: 0x00023CBF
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

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001DD8 RID: 7640 RVA: 0x00025AC8 File Offset: 0x00023CC8
		// (set) Token: 0x06001DD9 RID: 7641 RVA: 0x00025AD0 File Offset: 0x00023CD0
		public List<ControllerMapEnabler_Rule_Editor> rules
		{
			get
			{
				return this._rules;
			}
			set
			{
				this._rules = value;
			}
		}

		// Token: 0x06001DDA RID: 7642 RVA: 0x00025AD9 File Offset: 0x00023CD9
		public ControllerMapEnabler_RuleSet_Editor()
		{
			this._rules = new List<ControllerMapEnabler_Rule_Editor>();
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x0008B3D0 File Offset: 0x000895D0
		public ControllerMapEnabler_RuleSet_Editor(ControllerMapEnabler_RuleSet_Editor A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("source");
			}
			this._id = A_1._id;
			this._name = A_1._name;
			this._tag = A_1._tag;
			this._rules = MiscTools.DeepClone<ControllerMapEnabler_Rule_Editor>(A_1._rules);
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x00025AEC File Offset: 0x00023CEC
		internal ControllerMapEnabler_RuleSet_Editor Clone()
		{
			return new ControllerMapEnabler_RuleSet_Editor(this);
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x0008B428 File Offset: 0x00089628
		internal ControllerMapEnabler.RuleSet ToRuntime()
		{
			List<ControllerMapEnabler.Rule> list = new List<ControllerMapEnabler.Rule>();
			if (this._rules != null)
			{
				for (int i = 0; i < this._rules.Count; i++)
				{
					if (this._rules[i] != null)
					{
						list.Add(this._rules[i].ToRuntime());
					}
				}
			}
			return new ControllerMapEnabler.RuleSet(true, this._tag, list);
		}

		// Token: 0x040012B8 RID: 4792
		[Serialize]
		[SerializeField]
		private int _id;

		// Token: 0x040012B9 RID: 4793
		[Serialize]
		[SerializeField]
		private string _name;

		// Token: 0x040012BA RID: 4794
		[SerializeField]
		[Serialize]
		private string _tag;

		// Token: 0x040012BB RID: 4795
		[SerializeField]
		[Serialize]
		private List<ControllerMapEnabler_Rule_Editor> _rules;
	}
}
