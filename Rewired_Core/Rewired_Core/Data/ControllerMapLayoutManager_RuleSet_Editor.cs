using System;
using System.Collections.Generic;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x020002A7 RID: 679
	[Preserve]
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[Serializable]
	public sealed class ControllerMapLayoutManager_RuleSet_Editor
	{
		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001DEC RID: 7660 RVA: 0x00025B82 File Offset: 0x00023D82
		// (set) Token: 0x06001DED RID: 7661 RVA: 0x00025B8A File Offset: 0x00023D8A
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

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x00025B93 File Offset: 0x00023D93
		// (set) Token: 0x06001DEF RID: 7663 RVA: 0x00025B9B File Offset: 0x00023D9B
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

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x00025BA4 File Offset: 0x00023DA4
		// (set) Token: 0x06001DF1 RID: 7665 RVA: 0x00025BAC File Offset: 0x00023DAC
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

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001DF2 RID: 7666 RVA: 0x00025BB5 File Offset: 0x00023DB5
		// (set) Token: 0x06001DF3 RID: 7667 RVA: 0x00025BBD File Offset: 0x00023DBD
		public List<ControllerMapLayoutManager_Rule_Editor> rules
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

		// Token: 0x06001DF4 RID: 7668 RVA: 0x00025BC6 File Offset: 0x00023DC6
		public ControllerMapLayoutManager_RuleSet_Editor()
		{
			this._rules = new List<ControllerMapLayoutManager_Rule_Editor>();
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x0008B558 File Offset: 0x00089758
		public ControllerMapLayoutManager_RuleSet_Editor(ControllerMapLayoutManager_RuleSet_Editor A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("source");
			}
			this._id = A_1._id;
			this._name = A_1._name;
			this._tag = A_1._tag;
			this._rules = MiscTools.DeepClone<ControllerMapLayoutManager_Rule_Editor>(A_1._rules);
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x00025BD9 File Offset: 0x00023DD9
		internal ControllerMapLayoutManager_RuleSet_Editor Clone()
		{
			return new ControllerMapLayoutManager_RuleSet_Editor(this);
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x0008B5B0 File Offset: 0x000897B0
		internal ControllerMapLayoutManager.RuleSet ToRuntime()
		{
			List<ControllerMapLayoutManager.Rule> list = new List<ControllerMapLayoutManager.Rule>();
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
			return new ControllerMapLayoutManager.RuleSet(true, this._tag, list);
		}

		// Token: 0x040012C1 RID: 4801
		[Serialize]
		[SerializeField]
		private int _id;

		// Token: 0x040012C2 RID: 4802
		[Serialize]
		[SerializeField]
		private string _name;

		// Token: 0x040012C3 RID: 4803
		[SerializeField]
		[Serialize]
		private string _tag;

		// Token: 0x040012C4 RID: 4804
		[Serialize]
		[SerializeField]
		private List<ControllerMapLayoutManager_Rule_Editor> _rules;
	}
}
