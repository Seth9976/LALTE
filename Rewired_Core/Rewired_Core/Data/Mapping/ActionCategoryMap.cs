using System;
using System.Collections.Generic;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.Data.Mapping
{
	// Token: 0x020002B2 RID: 690
	[Serializable]
	public sealed class ActionCategoryMap
	{
		// Token: 0x06001E27 RID: 7719 RVA: 0x00025E94 File Offset: 0x00024094
		public IEnumerable<int> ActionIdsInCategory(int categoryId)
		{
			if (this.list == null)
			{
				yield break;
			}
			int num = this.IndexOfCategory(categoryId);
			if (num < 0)
			{
				yield break;
			}
			foreach (int num2 in this.list[num].ActionIds)
			{
				yield return num2;
			}
			IEnumerator<int> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x00025EAB File Offset: 0x000240AB
		public ActionCategoryMap()
		{
			this.list = new List<ActionCategoryMap.Entry>();
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x0008B7D8 File Offset: 0x000899D8
		public ActionCategoryMap(ActionCategoryMap A_1)
		{
			if (A_1.list != null)
			{
				this.list = new List<ActionCategoryMap.Entry>(A_1.list.Count);
				for (int i = 0; i < A_1.list.Count; i++)
				{
					this.list[i] = A_1.list[i].Clone();
				}
			}
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x00025EBE File Offset: 0x000240BE
		public void AddCategory(int id)
		{
			this.list.Add(new ActionCategoryMap.Entry(id));
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x0008B83C File Offset: 0x00089A3C
		public void RemoveCategory(int id)
		{
			int num = this.IndexOfCategory(id);
			if (num < 0)
			{
				return;
			}
			this.list.RemoveAt(num);
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x0008B864 File Offset: 0x00089A64
		public bool ReorderCategory(int id, bool offsetDown)
		{
			int num = this.IndexOfCategory(id);
			if (num < 0)
			{
				return false;
			}
			if (!offsetDown && num == 0)
			{
				return false;
			}
			if (offsetDown && num >= this.list.Count - 1)
			{
				return false;
			}
			ActionCategoryMap.Entry entry = this.list[num];
			if (offsetDown)
			{
				this.list[num] = this.list[num + 1];
				this.list[num + 1] = entry;
			}
			else
			{
				this.list[num] = this.list[num - 1];
				this.list[num - 1] = entry;
			}
			return true;
		}

		// Token: 0x06001E2D RID: 7725 RVA: 0x0008B904 File Offset: 0x00089B04
		public bool ChangeCategory(int actionId, int newCategoryId)
		{
			if (this.list == null)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < this.list.Count; i++)
			{
				if (this.list[i].ContainsAction(actionId))
				{
					this.list[i].RemoveAction(actionId);
				}
			}
			for (int j = 0; j < this.list.Count; j++)
			{
				if (this.list[j].categoryId == newCategoryId)
				{
					this.list[j].AddAction(actionId);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x0008B998 File Offset: 0x00089B98
		public int IndexOfCategory(int id)
		{
			if (this.list == null)
			{
				return -1;
			}
			for (int i = 0; i < this.list.Count; i++)
			{
				if (this.list[i].categoryId == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x0008B9DC File Offset: 0x00089BDC
		public bool AddAction(int categoryId, int actionId)
		{
			if (this.list == null)
			{
				return false;
			}
			int num = this.IndexOfCategory(categoryId);
			if (num < 0)
			{
				return false;
			}
			this.list[num].AddAction(actionId);
			return true;
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x0008BA14 File Offset: 0x00089C14
		public bool InsertAction(int categoryId, int actionId, int index)
		{
			if (index < 0)
			{
				return false;
			}
			int num = this.IndexOfCategory(categoryId);
			return num >= 0 && this.list[num].InsertAction(actionId, index);
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x0008BA48 File Offset: 0x00089C48
		public bool ReorderAction(int categoryId, int actionId, bool offsetDown, bool offsetNow)
		{
			int num = this.IndexOfCategory(categoryId);
			return num >= 0 && this.list[num].ReorderAction(actionId, offsetDown, offsetNow);
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x0008BA78 File Offset: 0x00089C78
		public void RemoveAction(int categoryId, int actionId)
		{
			int num = this.IndexOfCategory(categoryId);
			if (num < 0)
			{
				return;
			}
			this.list[num].RemoveAction(actionId);
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x0008BAA4 File Offset: 0x00089CA4
		public int IndexOfAction(int categoryId, int actionId)
		{
			int num = this.IndexOfCategory(categoryId);
			if (num < 0)
			{
				return -1;
			}
			return this.list[num].IndexOfAction(actionId);
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x00025ED1 File Offset: 0x000240D1
		public ActionCategoryMap Clone()
		{
			return new ActionCategoryMap(this);
		}

		// Token: 0x040012EE RID: 4846
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private List<ActionCategoryMap.Entry> list;

		// Token: 0x020002B3 RID: 691
		[Serializable]
		public class Entry
		{
			// Token: 0x17000640 RID: 1600
			// (get) Token: 0x06001E35 RID: 7733 RVA: 0x00025ED9 File Offset: 0x000240D9
			public IEnumerable<int> ActionIds
			{
				get
				{
					if (this.actionIds == null)
					{
						yield break;
					}
					int num;
					for (int i = 0; i < this.actionIds.Count; i = num + 1)
					{
						yield return this.actionIds[i];
						num = i;
					}
					yield break;
				}
			}

			// Token: 0x06001E36 RID: 7734 RVA: 0x00025EE9 File Offset: 0x000240E9
			public Entry()
			{
				this.actionIds = new List<int>();
			}

			// Token: 0x06001E37 RID: 7735 RVA: 0x00025EFC File Offset: 0x000240FC
			public Entry(int A_1)
				: this()
			{
				this.categoryId = A_1;
			}

			// Token: 0x06001E38 RID: 7736 RVA: 0x00025F0B File Offset: 0x0002410B
			public Entry(ActionCategoryMap.Entry A_1)
			{
				this.actionIds = ListTools.ShallowCopy<int>(A_1.actionIds);
			}

			// Token: 0x06001E39 RID: 7737 RVA: 0x00025F24 File Offset: 0x00024124
			public void AddAction(int actionId)
			{
				if (this.actionIds.Contains(actionId))
				{
					return;
				}
				this.actionIds.Add(actionId);
			}

			// Token: 0x06001E3A RID: 7738 RVA: 0x0008BAD4 File Offset: 0x00089CD4
			public bool InsertAction(int actionId, int index)
			{
				if (index < 0)
				{
					return false;
				}
				if (this.actionIds.Contains(actionId))
				{
					return true;
				}
				if (index >= this.actionIds.Count)
				{
					this.actionIds.Add(actionId);
				}
				else
				{
					this.actionIds.Insert(index, actionId);
				}
				return true;
			}

			// Token: 0x06001E3B RID: 7739 RVA: 0x0008BB24 File Offset: 0x00089D24
			public bool ReorderAction(int actionId, bool offsetDown, bool offsetNow)
			{
				int num = this.IndexOfAction(actionId);
				if (num < 0)
				{
					return false;
				}
				if (!offsetDown && num == 0)
				{
					return false;
				}
				if (offsetDown && num >= this.actionIds.Count - 1)
				{
					return false;
				}
				if (!offsetNow)
				{
					return true;
				}
				int num2 = this.actionIds[num];
				if (offsetDown)
				{
					this.actionIds[num] = this.actionIds[num + 1];
					this.actionIds[num + 1] = num2;
				}
				else
				{
					this.actionIds[num] = this.actionIds[num - 1];
					this.actionIds[num - 1] = num2;
				}
				return true;
			}

			// Token: 0x06001E3C RID: 7740 RVA: 0x0008BBC8 File Offset: 0x00089DC8
			public void RemoveAction(int actionId)
			{
				int num = this.IndexOfAction(actionId);
				if (num < 0)
				{
					return;
				}
				this.actionIds.RemoveAt(num);
			}

			// Token: 0x06001E3D RID: 7741 RVA: 0x0008BBF0 File Offset: 0x00089DF0
			public int IndexOfAction(int id)
			{
				if (this.actionIds == null)
				{
					return -1;
				}
				for (int i = 0; i < this.actionIds.Count; i++)
				{
					if (this.actionIds[i] == id)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x06001E3E RID: 7742 RVA: 0x00025F41 File Offset: 0x00024141
			public bool ContainsAction(int id)
			{
				return this.IndexOfAction(id) >= 0;
			}

			// Token: 0x06001E3F RID: 7743 RVA: 0x00025F50 File Offset: 0x00024150
			public ActionCategoryMap.Entry Clone()
			{
				return new ActionCategoryMap.Entry(this);
			}

			// Token: 0x040012EF RID: 4847
			public int categoryId;

			// Token: 0x040012F0 RID: 4848
			public List<int> actionIds;
		}
	}
}
