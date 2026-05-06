using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Rewired.Config;
using Rewired.Data.Mapping;
using Rewired.Utils;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x02000267 RID: 615
	[Serializable]
	public sealed class UserData
	{
		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001B2A RID: 6954 RVA: 0x00024302 File Offset: 0x00022502
		// (set) Token: 0x06001B2B RID: 6955 RVA: 0x0002430A File Offset: 0x0002250A
		internal IList<Player_Editor> TRvUaLrMncncNICwNGjxXhhpJuuS { get; private set; }

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001B2C RID: 6956 RVA: 0x00024313 File Offset: 0x00022513
		// (set) Token: 0x06001B2D RID: 6957 RVA: 0x0002431B File Offset: 0x0002251B
		internal IList<InputAction> QlYAgChVjXUzHYxnJoffqQWkTTvS { get; private set; }

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001B2E RID: 6958 RVA: 0x00024324 File Offset: 0x00022524
		// (set) Token: 0x06001B2F RID: 6959 RVA: 0x0002432C File Offset: 0x0002252C
		internal IList<InputCategory> BoxrfoMvTEWcHvULSeGMFTqTYAZb { get; private set; }

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001B30 RID: 6960 RVA: 0x00024335 File Offset: 0x00022535
		// (set) Token: 0x06001B31 RID: 6961 RVA: 0x0002433D File Offset: 0x0002253D
		internal IList<InputBehavior> MIkTTejLEfxOrbnWcGnbfNPphzyZA { get; private set; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001B32 RID: 6962 RVA: 0x00024346 File Offset: 0x00022546
		// (set) Token: 0x06001B33 RID: 6963 RVA: 0x0002434E File Offset: 0x0002254E
		internal IList<InputMapCategory> AGxBalrFbKrrMxxYKfraFfkBXywE { get; private set; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x00024357 File Offset: 0x00022557
		// (set) Token: 0x06001B35 RID: 6965 RVA: 0x0002435F File Offset: 0x0002255F
		internal IList<InputLayout> uoCAxxqfvjTdDgMYQdNhEoMSFQMMA { get; private set; }

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001B36 RID: 6966 RVA: 0x00024368 File Offset: 0x00022568
		// (set) Token: 0x06001B37 RID: 6967 RVA: 0x00024370 File Offset: 0x00022570
		internal IList<InputLayout> PmmANuAYmYicvNkYSAPQyjanYLtEA { get; private set; }

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001B38 RID: 6968 RVA: 0x00024379 File Offset: 0x00022579
		// (set) Token: 0x06001B39 RID: 6969 RVA: 0x00024381 File Offset: 0x00022581
		internal IList<InputLayout> YkNoAUYHEIIbwvmaKEfgsVFDeUAgA { get; private set; }

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001B3A RID: 6970 RVA: 0x0002438A File Offset: 0x0002258A
		// (set) Token: 0x06001B3B RID: 6971 RVA: 0x00024392 File Offset: 0x00022592
		internal IList<InputLayout> gzkxfbpuZQSFtVupQqRViqFzipxgA { get; private set; }

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001B3C RID: 6972 RVA: 0x0002439B File Offset: 0x0002259B
		// (set) Token: 0x06001B3D RID: 6973 RVA: 0x000243A3 File Offset: 0x000225A3
		internal IList<ControllerMap_Editor> jhhBAqthwFBOxghBNTcpxjtBgzkP { get; private set; }

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001B3E RID: 6974 RVA: 0x000243AC File Offset: 0x000225AC
		// (set) Token: 0x06001B3F RID: 6975 RVA: 0x000243B4 File Offset: 0x000225B4
		internal IList<ControllerMap_Editor> NIocFEjMQZJBBbxYnVgGKVCidStc { get; private set; }

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001B40 RID: 6976 RVA: 0x000243BD File Offset: 0x000225BD
		// (set) Token: 0x06001B41 RID: 6977 RVA: 0x000243C5 File Offset: 0x000225C5
		internal IList<ControllerMap_Editor> PupaUqKIVGjadooIoLwryhjxAZTU { get; private set; }

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001B42 RID: 6978 RVA: 0x000243CE File Offset: 0x000225CE
		// (set) Token: 0x06001B43 RID: 6979 RVA: 0x000243D6 File Offset: 0x000225D6
		internal IList<ControllerMap_Editor> MXGMuEdezfAVrPcInwNdBreNlbmQ { get; private set; }

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001B44 RID: 6980 RVA: 0x000243DF File Offset: 0x000225DF
		// (set) Token: 0x06001B45 RID: 6981 RVA: 0x000243E7 File Offset: 0x000225E7
		internal IList<ControllerMapLayoutManager_RuleSet_Editor> YolVfhTgkCGyHoEiWaarNFwtZxmK { get; private set; }

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001B46 RID: 6982 RVA: 0x000243F0 File Offset: 0x000225F0
		// (set) Token: 0x06001B47 RID: 6983 RVA: 0x000243F8 File Offset: 0x000225F8
		internal IList<ControllerMapEnabler_RuleSet_Editor> YPBMpuOImNzENjZdkEJAjGqqFzBDA { get; private set; }

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06001B48 RID: 6984 RVA: 0x00024401 File Offset: 0x00022601
		public ConfigVars ConfigVars
		{
			get
			{
				return this.configVars;
			}
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x00024409 File Offset: 0x00022609
		internal IEnumerable<InputMapCategory> cBgEzDTqRJZnGlXkFPMCoHChZKCI(string A_1)
		{
			if (A_1 == null || A_1 == string.Empty)
			{
				yield break;
			}
			if (this.mapCategories == null)
			{
				yield break;
			}
			int num;
			for (int i = 0; i < this.mapCategories.Count; i = num + 1)
			{
				if (this.mapCategories[i].tag.Equals(A_1, 5))
				{
					yield return this.mapCategories[i];
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001B4A RID: 6986 RVA: 0x00024420 File Offset: 0x00022620
		internal IEnumerable<InputMapCategory> sYgVgOLCqcewNpIzASJMMIltvxoI
		{
			get
			{
				if (this.mapCategories == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.mapCategories.Count; i = num + 1)
				{
					if (this.mapCategories[i].userAssignable)
					{
						yield return this.mapCategories[i];
					}
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x00024430 File Offset: 0x00022630
		internal IEnumerable<InputMapCategory> IckIFOfSaCgcTytFiFeCIGVSjIYpA(string A_1)
		{
			if (A_1 == null || A_1 == string.Empty)
			{
				yield break;
			}
			if (this.mapCategories == null)
			{
				yield break;
			}
			int num;
			for (int i = 0; i < this.mapCategories.Count; i = num + 1)
			{
				if (this.mapCategories[i].userAssignable && this.mapCategories[i].tag.Equals(A_1, 5))
				{
					yield return this.mapCategories[i];
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x00024447 File Offset: 0x00022647
		internal IEnumerable<InputCategory> AgLOosIvbFoJZZzPDQVsPLzybOxhA(string A_1)
		{
			if (A_1 == null || A_1 == string.Empty)
			{
				yield break;
			}
			if (this.actionCategories == null)
			{
				yield break;
			}
			int num;
			for (int i = 0; i < this.actionCategories.Count; i = num + 1)
			{
				if (this.actionCategories[i].tag.Equals(A_1, 5))
				{
					yield return this.actionCategories[i];
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001B4D RID: 6989 RVA: 0x0002445E File Offset: 0x0002265E
		internal IEnumerable<InputCategory> nqCIiAnrzfKbOVWNfVclUeylEWVhA
		{
			get
			{
				if (this.actionCategories == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.actionCategories.Count; i = num + 1)
				{
					if (this.actionCategories[i].userAssignable)
					{
						yield return this.actionCategories[i];
					}
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x0002446E File Offset: 0x0002266E
		internal IEnumerable<InputCategory> qkoHMJJyMblSdSWFzIobcniunYQI(string A_1)
		{
			if (A_1 == null || A_1 == string.Empty)
			{
				yield break;
			}
			if (this.actionCategories == null)
			{
				yield break;
			}
			int num;
			for (int i = 0; i < this.actionCategories.Count; i = num + 1)
			{
				if (this.actionCategories[i].userAssignable && this.actionCategories[i].tag.Equals(A_1, 5))
				{
					yield return this.actionCategories[i];
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001B4F RID: 6991 RVA: 0x00024485 File Offset: 0x00022685
		internal IEnumerable<InputAction> dCAElBabLPjItGxMvpzDTTIdbFvw
		{
			get
			{
				if (this.actions == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.actions.Count; i = num + 1)
				{
					InputAction inputAction = this.actions[i];
					InputCategory actionCategoryById = this.GetActionCategoryById(inputAction.categoryId);
					if (actionCategoryById != null && actionCategoryById.userAssignable && inputAction.userAssignable)
					{
						yield return inputAction;
					}
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x00024495 File Offset: 0x00022695
		internal IEnumerable<InputAction> DggCgScEwREIibCBXYotfwEmiCOc(int A_1, bool A_2)
		{
			if (this.actions == null || this.actionCategories == null)
			{
				yield break;
			}
			if (A_2)
			{
				foreach (int num in this.SortedActionIdsInCategory(A_1))
				{
					InputAction actionById = this.GetActionById(num);
					if (actionById != null)
					{
						yield return actionById;
					}
				}
				IEnumerator<int> enumerator = null;
			}
			else
			{
				int num2;
				for (int i = 0; i < this.actions.Count; i = num2 + 1)
				{
					if (this.actions[i].categoryId == A_1)
					{
						yield return this.actions[i];
					}
					num2 = i;
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x000244B3 File Offset: 0x000226B3
		internal IEnumerable<InputAction> DggCgScEwREIibCBXYotfwEmiCOc(string A_1, bool A_2)
		{
			if (this.actions == null || this.actionCategories == null)
			{
				yield break;
			}
			if (A_1 == null || A_1 == string.Empty)
			{
				yield break;
			}
			int num = this.IndexOfActionCategory(A_1);
			if (num < 0)
			{
				yield break;
			}
			InputCategory actionCategory = this.GetActionCategory(num);
			if (A_2)
			{
				foreach (int num2 in this.SortedActionIdsInCategory(actionCategory.id))
				{
					InputAction actionById = this.GetActionById(num2);
					if (actionById != null)
					{
						yield return actionById;
					}
				}
				IEnumerator<int> enumerator = null;
			}
			else
			{
				int num3;
				for (int i = 0; i < this.actions.Count; i = num3 + 1)
				{
					if (this.actions[i].categoryId == actionCategory.id)
					{
						yield return this.actions[i];
					}
					num3 = i;
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x000244D1 File Offset: 0x000226D1
		internal IEnumerable<InputAction> SQFogwbLdASZzHjZCJsMgFNrkkzk(string A_1)
		{
			if (this.actions == null || this.actionCategories == null)
			{
				yield break;
			}
			if (A_1 == null || A_1 == string.Empty)
			{
				yield break;
			}
			int count = this.actions.Count;
			int num;
			for (int i = 0; i < this.actionCategories.Count; i = num + 1)
			{
				if (this.actionCategories[i].tag.Equals(A_1, 5))
				{
					InputCategory inputCategory = this.actionCategories[i];
					for (int j = 0; j < count; j = num + 1)
					{
						if (inputCategory.id == this.actions[j].categoryId)
						{
							yield return this.actions[j];
						}
						num = j;
					}
					inputCategory = null;
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x000244E8 File Offset: 0x000226E8
		internal IEnumerable<InputAction> ikSiqqucnVvJasWHHKHkYCalpkCQ(int A_1, bool A_2)
		{
			if (this.actions == null || this.actionCategories == null)
			{
				yield break;
			}
			InputCategory actionCategoryById = this.GetActionCategoryById(A_1);
			if (actionCategoryById == null || !actionCategoryById.userAssignable)
			{
				yield break;
			}
			if (A_2)
			{
				foreach (int num in this.SortedActionIdsInCategory(actionCategoryById.id))
				{
					InputAction actionById = this.GetActionById(num);
					if (actionById != null && actionById.userAssignable)
					{
						yield return actionById;
					}
				}
				IEnumerator<int> enumerator = null;
			}
			else
			{
				int num2;
				for (int i = 0; i < this.actions.Count; i = num2 + 1)
				{
					InputAction inputAction = this.actions[i];
					if (inputAction.categoryId == actionCategoryById.id && inputAction.userAssignable)
					{
						yield return inputAction;
					}
					num2 = i;
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x00024506 File Offset: 0x00022706
		internal IEnumerable<InputAction> ikSiqqucnVvJasWHHKHkYCalpkCQ(string A_1, bool A_2)
		{
			if (this.actions == null || this.actionCategories == null)
			{
				yield break;
			}
			InputCategory actionCategory = this.GetActionCategory(A_1);
			if (actionCategory == null || !actionCategory.userAssignable)
			{
				yield break;
			}
			if (A_2)
			{
				foreach (int num in this.SortedActionIdsInCategory(actionCategory.id))
				{
					InputAction actionById = this.GetActionById(num);
					if (actionById != null && actionById.userAssignable)
					{
						yield return actionById;
					}
				}
				IEnumerator<int> enumerator = null;
			}
			else
			{
				int num2;
				for (int i = 0; i < this.actions.Count; i = num2 + 1)
				{
					InputAction inputAction = this.actions[i];
					if (inputAction.categoryId == actionCategory.id && inputAction.userAssignable)
					{
						yield return inputAction;
					}
					num2 = i;
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x00024524 File Offset: 0x00022724
		public UserData()
			: this(true)
		{
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x00080F38 File Offset: 0x0007F138
		private UserData(bool A_1)
		{
			if (A_1)
			{
				this.configVars.updateLoop = UpdateLoopSetting.Update;
				this.configVars.defaultJoystickAxis2DDeadZoneType = DeadZone2DType.Radial;
				this.configVars.defaultJoystickAxis2DSensitivityType = AxisSensitivity2DType.Radial;
				Player_Editor player_Editor = this.iDyaoFGggcNMpjNlDMeCzYeJHuuB();
				player_Editor.name = "System";
				player_Editor.descriptiveName = player_Editor.name;
				player_Editor.id = 9999999;
				player_Editor.startPlaying = true;
				player_Editor.assignMouseOnStart = true;
				player_Editor.assignKeyboardOnStart = true;
				player_Editor.excludeFromControllerAutoAssignment = true;
				this.players.Add(player_Editor);
				InputCategory inputCategory = this.bELiihLTQDDLVXjbJFioDKIkOMfL();
				inputCategory.name = "Default";
				inputCategory.descriptiveName = inputCategory.name;
				this.actionCategories.Add(inputCategory);
				this.actionCategoryMap.AddCategory(inputCategory.id);
				InputBehavior inputBehavior = this.MpnJYasMVahwDZMDucTbgBUMHxIc();
				inputBehavior.name = "Default";
				this.inputBehaviors.Add(inputBehavior);
				InputMapCategory inputMapCategory = this.MzYadVWESkIXOjcpKEahvLZkSZwc();
				inputMapCategory.name = "Default";
				inputMapCategory.descriptiveName = inputMapCategory.name;
				this.mapCategories.Add(inputMapCategory);
				InputLayout inputLayout = this.HUaEokegjCjYXshXNYucFvUPahVQA();
				inputLayout.name = "Default";
				inputLayout.descriptiveName = inputLayout.name;
				this.joystickLayouts.Add(inputLayout);
				InputLayout inputLayout2 = this.cqBQnIYvHLiyhvhbOzdiOdSETexG();
				inputLayout2.name = "Default";
				inputLayout2.descriptiveName = inputLayout2.name;
				this.keyboardLayouts.Add(inputLayout2);
				InputLayout inputLayout3 = this.COSZPdLtdZIvDMVuFLmhiggfDdTQ();
				inputLayout3.name = "Default";
				inputLayout3.descriptiveName = inputLayout3.name;
				this.mouseLayouts.Add(inputLayout3);
				InputLayout inputLayout4 = this.RwSRWGZkottcSkjQXwNmKjfYGVUG();
				inputLayout4.name = "Default";
				inputLayout4.descriptiveName = inputLayout4.name;
				this.customControllerLayouts.Add(inputLayout3);
			}
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x000811C8 File Offset: 0x0007F3C8
		[CustomObfuscation(rename = false)]
		internal void SetDefaultValuesOnCreation()
		{
			this.configVars.platformVars_osxStandalone = new ConfigVars.PlatformVars_OSXStandalone();
			this.configVars.platformVars_osxStandalone.useAppleGameController = true;
			this.configVars.platformVars_windowsStandalone = new ConfigVars.PlatformVars_WindowsStandalone();
			this.configVars.platformVars_windowsStandalone.useWindowsGamingInput = true;
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x00081218 File Offset: 0x0007F418
		public List<InputAction> GetActions_Copy()
		{
			List<InputAction> list = new List<InputAction>();
			for (int i = 0; i < this.actions.Count; i++)
			{
				list.Add(this.actions[i]);
			}
			return list;
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x00081254 File Offset: 0x0007F454
		public List<InputBehavior> GetInputBehaviors_Copy()
		{
			List<InputBehavior> list = new List<InputBehavior>();
			for (int i = 0; i < this.inputBehaviors.Count; i++)
			{
				list.Add(this.inputBehaviors[i].Clone());
			}
			return list;
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x00081298 File Offset: 0x0007F498
		public List<KeyboardMap> GetKeyboardMaps_Copy()
		{
			List<KeyboardMap> list = new List<KeyboardMap>();
			for (int i = 0; i < this.keyboardMaps.Count; i++)
			{
				KeyboardMap keyboardMap = this.keyboardMaps[i].cgcgjyWqYCjljBOpGyVlDKJxxZTk(this.containsActionDelegate);
				list.Add(keyboardMap);
			}
			return list;
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x000812E4 File Offset: 0x0007F4E4
		public List<MouseMap> GetMouseMaps_Copy()
		{
			List<MouseMap> list = new List<MouseMap>();
			for (int i = 0; i < this.mouseMaps.Count; i++)
			{
				MouseMap mouseMap = this.mouseMaps[i].brwFZaHhKOvPkzrqGSDcERRsejLcA(this.containsActionDelegate);
				list.Add(mouseMap);
			}
			return list;
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001B5C RID: 7004 RVA: 0x0002452D File Offset: 0x0002272D
		public int playerCount
		{
			get
			{
				if (this.players == null)
				{
					return 0;
				}
				return this.players.Count;
			}
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x00024544 File Offset: 0x00022744
		public void AddPlayer()
		{
			this.players.Add(this.iDyaoFGggcNMpjNlDMeCzYeJHuuB());
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x00024557 File Offset: 0x00022757
		public void InsertPlayer(int index)
		{
			if (index < 0 || index >= this.players.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.players.Insert(index, this.iDyaoFGggcNMpjNlDMeCzYeJHuuB());
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x00024588 File Offset: 0x00022788
		public void DeletePlayer(int index)
		{
			if (this.players == null || index < 0 || index >= this.players.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.players.RemoveAt(index);
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x000245BB File Offset: 0x000227BB
		public bool ReorderPlayer(int index, bool offsetDown, bool offsetNow)
		{
			return ListTools.OffsetAtIndex<Player_Editor>(this.players, index, offsetDown, offsetNow);
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x00081330 File Offset: 0x0007F530
		public void DuplicatePlayer(int index)
		{
			if (this.players == null || index < 0 || index >= this.players.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			Player_Editor player_Editor = this.players[index].Clone();
			player_Editor.id = this.GetNewPlayerId();
			player_Editor.name = StringTools.IterateName(player_Editor.name, -1, this.GetPlayerNames());
			player_Editor.assignMouseOnStart = false;
			if (index == this.players.Count - 1)
			{
				this.players.Add(player_Editor);
				return;
			}
			this.players.Insert(index + 1, player_Editor);
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x000813CC File Offset: 0x0007F5CC
		public string[] GetPlayerNames()
		{
			if (this.players == null)
			{
				return null;
			}
			string[] array = new string[this.players.Count];
			for (int i = 0; i < this.players.Count; i++)
			{
				array[i] = this.players[i].name;
			}
			return array;
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x00081420 File Offset: 0x0007F620
		public int GetPlayerNames(IList<string> results)
		{
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			results.Clear();
			if (this.players == null)
			{
				return 0;
			}
			for (int i = 0; i < this.players.Count; i++)
			{
				results.Add(this.players[i].name);
			}
			return results.Count;
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x00081480 File Offset: 0x0007F680
		public int[] GetPlayerIds()
		{
			if (this.players == null)
			{
				return null;
			}
			int[] array = new int[this.players.Count];
			for (int i = 0; i < this.players.Count; i++)
			{
				array[i] = this.players[i].id;
			}
			return array;
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x000814D4 File Offset: 0x0007F6D4
		public int[] GetPlayerRuntimeIds()
		{
			if (this.players == null)
			{
				return null;
			}
			int[] array = new int[this.players.Count];
			for (int i = 0; i < this.players.Count; i++)
			{
				if (i == 0)
				{
					array[i] = 9999999;
				}
				else
				{
					array[i] = i - 1;
				}
			}
			return array;
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x00081528 File Offset: 0x0007F728
		public int GetPlayerRuntimeIds(IList<int> results)
		{
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			results.Clear();
			if (this.players == null)
			{
				return 0;
			}
			for (int i = 0; i < this.players.Count; i++)
			{
				if (i == 0)
				{
					results.Add(9999999);
				}
				else
				{
					results.Add(i - 1);
				}
			}
			return results.Count;
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x00081588 File Offset: 0x0007F788
		public string GetPlayerNameById(int id)
		{
			if (this.players == null)
			{
				return string.Empty;
			}
			for (int i = 0; i < this.players.Count; i++)
			{
				if (this.players[i].id == id)
				{
					return this.players[i].name;
				}
			}
			return string.Empty;
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x000245CB File Offset: 0x000227CB
		public Player_Editor GetPlayer(int index)
		{
			if (this.players == null || index < 0 || index >= this.players.Count)
			{
				return null;
			}
			return this.players[index];
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x000815E4 File Offset: 0x0007F7E4
		public int GetPlayerId(string name)
		{
			if (this.players == null)
			{
				return -1;
			}
			for (int i = 0; i < this.players.Count; i++)
			{
				if (this.players[i].name.Equals(name, 5))
				{
					return this.players[i].id;
				}
			}
			return -1;
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x00081640 File Offset: 0x0007F840
		public bool IsMouseAssigned()
		{
			if (this.players == null)
			{
				return false;
			}
			int count = this.players.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.players[i].assignMouseOnStart)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x00081688 File Offset: 0x0007F888
		public void ClearMouseAssignments()
		{
			if (this.players == null)
			{
				return;
			}
			int count = this.players.Count;
			for (int i = 0; i < count; i++)
			{
				this.players[i].assignMouseOnStart = false;
			}
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x000816C8 File Offset: 0x0007F8C8
		public bool IsKeyboardAssigned()
		{
			if (this.players == null)
			{
				return false;
			}
			int count = this.players.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.players[i].assignKeyboardOnStart)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x00081710 File Offset: 0x0007F910
		public void ClearKeyboardAssignments()
		{
			if (this.players == null)
			{
				return;
			}
			int count = this.players.Count;
			for (int i = 0; i < count; i++)
			{
				this.players[i].assignKeyboardOnStart = false;
			}
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x00081750 File Offset: 0x0007F950
		public void AddAction(int categoryId)
		{
			InputAction inputAction = this.WPkVulnTRTSAQCyceGaMlyrqBarl();
			inputAction.categoryId = categoryId;
			this.actions.Add(inputAction);
			this.actionCategoryMap.AddAction(categoryId, inputAction.id);
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x0008178C File Offset: 0x0007F98C
		public void InsertAction(int categoryId, int actionId)
		{
			if (this.actions == null)
			{
				return;
			}
			InputAction inputAction = this.WPkVulnTRTSAQCyceGaMlyrqBarl();
			inputAction.categoryId = categoryId;
			this.actions.Add(inputAction);
			int num = this.actionCategoryMap.IndexOfAction(categoryId, actionId);
			this.actionCategoryMap.InsertAction(categoryId, inputAction.id, num);
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x000817E0 File Offset: 0x0007F9E0
		public void DeleteAction(int categoryId, int actionId)
		{
			if (this.IndexOfActionCategory(categoryId) < 0)
			{
				return;
			}
			int num = this.IndexOfAction(actionId);
			if (num < 0)
			{
				return;
			}
			this.actions.RemoveAt(num);
			this.actionCategoryMap.RemoveAction(categoryId, actionId);
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x000245F5 File Offset: 0x000227F5
		public bool ReorderAction(int categoryId, int actionId, bool offsetDown, bool offsetNow)
		{
			return this.actionCategoryMap.ReorderAction(categoryId, actionId, offsetDown, offsetNow);
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x00081820 File Offset: 0x0007FA20
		public int DuplicateAction_FromButton(int categoryId, int actionId)
		{
			if (this.IndexOfActionCategory(categoryId) < 0)
			{
				return -1;
			}
			int num = this.IndexOfAction(actionId);
			if (num < 0)
			{
				return -1;
			}
			InputAction actionById = this.GetActionById(actionId);
			if (actionById == null)
			{
				return -1;
			}
			InputAction inputAction = actionById.Clone();
			inputAction.id = this.GetNewActionId();
			inputAction.name = StringTools.IterateName(inputAction.name, -1, this.GetActionNames());
			if (num == this.actions.Count - 1)
			{
				this.actions.Add(inputAction);
				this.actionCategoryMap.AddAction(categoryId, inputAction.id);
				return this.actions.Count - 1;
			}
			this.actions.Insert(num + 1, inputAction);
			int num2 = this.actionCategoryMap.IndexOfAction(categoryId, actionId);
			this.actionCategoryMap.InsertAction(categoryId, inputAction.id, num2 + 1);
			return num + 1;
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x000818F4 File Offset: 0x0007FAF4
		private int TvlVxZrkejknsHZuKPOobbEtlRgv(int A_1, InputAction A_2)
		{
			if (this.IndexOfActionCategory(A_1) < 0)
			{
				return -1;
			}
			InputAction inputAction = A_2.Clone();
			inputAction.id = this.GetNewActionId();
			inputAction.name = StringTools.IterateName(inputAction.name, -1, this.GetActionNames());
			this.actions.Add(inputAction);
			return this.actions.Count - 1;
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x00081954 File Offset: 0x0007FB54
		public string[] GetActionNames()
		{
			if (this.actions == null)
			{
				return null;
			}
			string[] array = new string[this.actions.Count];
			for (int i = 0; i < this.actions.Count; i++)
			{
				array[i] = this.actions[i].name;
			}
			return array;
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x000819A8 File Offset: 0x0007FBA8
		public int GetActionNames(IList<string> results)
		{
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			results.Clear();
			if (this.actions == null)
			{
				return 0;
			}
			for (int i = 0; i < this.actions.Count; i++)
			{
				results.Add(this.actions[i].name);
			}
			return results.Count;
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x00081A08 File Offset: 0x0007FC08
		public int[] GetActionIds()
		{
			if (this.actions == null)
			{
				return null;
			}
			int[] array = new int[this.actions.Count];
			for (int i = 0; i < this.actions.Count; i++)
			{
				array[i] = this.actions[i].id;
			}
			return array;
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x00081A5C File Offset: 0x0007FC5C
		public int GetActionIds(IList<int> results)
		{
			if (results == null)
			{
				throw new ArgumentNullException("results");
			}
			results.Clear();
			if (this.actions == null)
			{
				return 0;
			}
			for (int i = 0; i < this.actions.Count; i++)
			{
				results.Add(this.actions[i].id);
			}
			return results.Count;
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x00081ABC File Offset: 0x0007FCBC
		public string GetActionNameById(int id)
		{
			if (this.actions == null)
			{
				return string.Empty;
			}
			for (int i = 0; i < this.actions.Count; i++)
			{
				if (this.actions[i].id == id)
				{
					return this.actions[i].name;
				}
			}
			return string.Empty;
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x00024607 File Offset: 0x00022807
		public InputAction GetAction(int index)
		{
			if (this.actions == null || index < 0 || index >= this.actions.Count)
			{
				return null;
			}
			return this.actions[index];
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x00081B18 File Offset: 0x0007FD18
		public InputAction GetAction(string name)
		{
			if (this.actions == null)
			{
				return null;
			}
			int num = this.IndexOfAction(name);
			if (num < 0)
			{
				return null;
			}
			return this.actions[num];
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x00081B4C File Offset: 0x0007FD4C
		public InputAction GetActionById(int id)
		{
			if (this.actions == null)
			{
				return null;
			}
			for (int i = 0; i < this.actions.Count; i++)
			{
				if (this.actions[i].id == id)
				{
					return this.actions[i];
				}
			}
			return null;
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x00081B9C File Offset: 0x0007FD9C
		public int GetActionId(string name)
		{
			if (this.actions == null)
			{
				return -1;
			}
			int num = this.IndexOfAction(name);
			if (num < 0)
			{
				return -1;
			}
			return this.actions[num].id;
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x00081BD4 File Offset: 0x0007FDD4
		public string[] GetSortedActionNamesInCategory(int id)
		{
			if (this.actionCategories == null || this.actions == null)
			{
				return null;
			}
			List<string> list = new List<string>();
			foreach (int num in this.actionCategoryMap.ActionIdsInCategory(id))
			{
				InputAction actionById = this.GetActionById(num);
				if (actionById != null)
				{
					list.Add(actionById.name);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x00024631 File Offset: 0x00022831
		public IEnumerable<string> SortedActionNamesInCategory(int id)
		{
			if (this.actionCategories == null || this.actions == null)
			{
				yield break;
			}
			foreach (int num in this.actionCategoryMap.ActionIdsInCategory(id))
			{
				InputAction actionById = this.GetActionById(num);
				if (actionById != null)
				{
					yield return actionById.name;
				}
			}
			IEnumerator<int> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x00081C58 File Offset: 0x0007FE58
		public string[] GetSortedActionDescriptiveNamesInCategory(int id)
		{
			if (this.actionCategories == null || this.actions == null)
			{
				return null;
			}
			List<string> list = new List<string>();
			foreach (int num in this.actionCategoryMap.ActionIdsInCategory(id))
			{
				InputAction actionById = this.GetActionById(num);
				if (actionById != null)
				{
					list.Add(actionById.descriptiveName);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x00024648 File Offset: 0x00022848
		public IEnumerable<string> SortedActionDescriptiveNamesInCategory(int id)
		{
			if (this.actionCategories == null || this.actions == null)
			{
				yield break;
			}
			foreach (int num in this.actionCategoryMap.ActionIdsInCategory(id))
			{
				InputAction actionById = this.GetActionById(num);
				if (actionById != null)
				{
					yield return actionById.descriptiveName;
				}
			}
			IEnumerator<int> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x00081CDC File Offset: 0x0007FEDC
		public int[] GetSortedActionIdsInCategory(int id)
		{
			if (this.actionCategories == null || this.actions == null)
			{
				return null;
			}
			List<int> list = new List<int>();
			foreach (int num in this.actionCategoryMap.ActionIdsInCategory(id))
			{
				list.Add(num);
			}
			return list.ToArray();
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x0002465F File Offset: 0x0002285F
		public IEnumerable<int> SortedActionIdsInCategory(int id)
		{
			if (this.actionCategories == null || this.actions == null)
			{
				yield break;
			}
			foreach (int num in this.actionCategoryMap.ActionIdsInCategory(id))
			{
				yield return num;
			}
			IEnumerator<int> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x00024676 File Offset: 0x00022876
		public bool ContainsAction(int id)
		{
			return this.IndexOfAction(id) >= 0;
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x00081D50 File Offset: 0x0007FF50
		public int IndexOfAction(int id)
		{
			if (this.actions == null)
			{
				return -1;
			}
			for (int i = 0; i < this.actions.Count; i++)
			{
				if (this.actions[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x00081D94 File Offset: 0x0007FF94
		public int IndexOfAction(string name)
		{
			if (this.actions == null)
			{
				return -1;
			}
			if (name == null || name == string.Empty)
			{
				return -1;
			}
			for (int i = 0; i < this.actions.Count; i++)
			{
				if (this.actions[i].name.Equals(name, 5))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x00081DF0 File Offset: 0x0007FFF0
		public void AddActionCategory()
		{
			InputCategory inputCategory = this.bELiihLTQDDLVXjbJFioDKIkOMfL();
			this.actionCategories.Add(inputCategory);
			this.actionCategoryMap.AddCategory(inputCategory.id);
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x00081E24 File Offset: 0x00080024
		public void InsertActionCategory(int index)
		{
			if (index < 0 || index >= this.actionCategories.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			InputCategory inputCategory = this.bELiihLTQDDLVXjbJFioDKIkOMfL();
			this.actionCategories.Insert(index, inputCategory);
			this.actionCategoryMap.AddCategory(inputCategory.id);
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x00081E74 File Offset: 0x00080074
		public void DeleteActionCategory(int index)
		{
			if (this.actionCategories == null || index < 0 || index >= this.actionCategories.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int id = this.actionCategories[index].id;
			this.actionCategoryMap.RemoveCategory(id);
			if (this.actions != null)
			{
				for (int i = this.actions.Count - 1; i >= 0; i--)
				{
					if (this.actions[i].categoryId == id)
					{
						this.actions.RemoveAt(i);
					}
				}
			}
			this.actionCategories.RemoveAt(index);
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x00024685 File Offset: 0x00022885
		public bool ReorderActionCategory(int index, bool offsetDown, bool offsetNow)
		{
			return index >= 0 && index < this.actionCategories.Count && ListTools.OffsetAtIndex<InputCategory>(this.actionCategories, index, offsetDown, offsetNow);
		}

		// Token: 0x06001B8A RID: 7050 RVA: 0x00081F10 File Offset: 0x00080110
		public void DuplicateActionCategory(int index, bool duplicateActions)
		{
			if (this.actionCategories == null || index < 0 || index >= this.actionCategories.Count)
			{
				return;
			}
			InputCategory inputCategory = new InputCategory(this.actionCategories[index]);
			inputCategory.id = this.GetNewActionCategoryId();
			inputCategory.name = StringTools.IterateName(inputCategory.name, -1, this.GetActionCategoryNames());
			if (index == this.actionCategories.Count - 1)
			{
				this.actionCategories.Add(inputCategory);
			}
			else
			{
				this.actionCategories.Insert(index + 1, inputCategory);
			}
			this.actionCategoryMap.AddCategory(inputCategory.id);
			if (duplicateActions && this.actions != null)
			{
				int id = inputCategory.id;
				int id2 = this.actionCategories[index].id;
				List<int> list = new List<int>();
				for (int i = 0; i < this.actions.Count; i++)
				{
					if (this.actions[i].categoryId == id2)
					{
						list.Add(i);
					}
				}
				Dictionary<int, int> dictionary = new Dictionary<int, int>(list.Count);
				for (int j = 0; j < list.Count; j++)
				{
					InputAction inputAction = this.actions[list[j]];
					int num = this.TvlVxZrkejknsHZuKPOobbEtlRgv(id2, inputAction);
					if (num >= 0)
					{
						InputAction inputAction2 = this.actions[num];
						inputAction2.categoryId = id;
						dictionary.Add(inputAction.id, inputAction2.id);
					}
				}
				foreach (int num2 in this.actionCategoryMap.ActionIdsInCategory(id2))
				{
					int num3;
					if (dictionary.TryGetValue(num2, ref num3))
					{
						this.actionCategoryMap.AddAction(id, num3);
					}
				}
			}
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x000820E8 File Offset: 0x000802E8
		public void ChangeActionCategory(int actionId, int newCategoryId)
		{
			int num = this.IndexOfAction(actionId);
			if (num < 0)
			{
				return;
			}
			if (this.actions[num].categoryId == newCategoryId)
			{
				return;
			}
			this.actionCategoryMap.ChangeCategory(actionId, newCategoryId);
			this.actions[num].categoryId = newCategoryId;
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x00082138 File Offset: 0x00080338
		public int GetActionCategoryCount(int id)
		{
			if (this.actionCategories == null)
			{
				return 0;
			}
			int num = 0;
			if (this.actions != null)
			{
				for (int i = 0; i < this.actions.Count; i++)
				{
					if (this.actions[i].categoryId == id)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x00082188 File Offset: 0x00080388
		public int GetActionCategoryIndex(int id)
		{
			if (this.actionCategories == null)
			{
				return 0;
			}
			for (int i = 0; i < this.actionCategories.Count; i++)
			{
				if (this.actionCategories[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x000821CC File Offset: 0x000803CC
		public string[] GetActionCategoryNames()
		{
			if (this.actionCategories == null)
			{
				return null;
			}
			string[] array = new string[this.actionCategories.Count];
			for (int i = 0; i < this.actionCategories.Count; i++)
			{
				array[i] = this.actionCategories[i].name;
			}
			return array;
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x00082220 File Offset: 0x00080420
		public int[] GetActionCategoryIds()
		{
			if (this.actionCategories == null)
			{
				return null;
			}
			int[] array = new int[this.actionCategories.Count];
			for (int i = 0; i < this.actionCategories.Count; i++)
			{
				array[i] = this.actionCategories[i].id;
			}
			return array;
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x000246A9 File Offset: 0x000228A9
		public InputCategory GetActionCategory(int index)
		{
			if (this.actionCategories == null || index < 0 || index >= this.actionCategories.Count)
			{
				return null;
			}
			return this.actionCategories[index];
		}

		// Token: 0x06001B91 RID: 7057 RVA: 0x00082274 File Offset: 0x00080474
		public InputCategory GetActionCategory(string name)
		{
			if (this.actionCategories == null)
			{
				return null;
			}
			int num = this.IndexOfActionCategory(name);
			if (num < 0)
			{
				return null;
			}
			return this.actionCategories[num];
		}

		// Token: 0x06001B92 RID: 7058 RVA: 0x000822A8 File Offset: 0x000804A8
		public InputCategory GetActionCategoryById(int id)
		{
			int num = this.IndexOfActionCategory(id);
			if (num < 0)
			{
				return null;
			}
			return this.actionCategories[num];
		}

		// Token: 0x06001B93 RID: 7059 RVA: 0x000822D0 File Offset: 0x000804D0
		public int GetActionCategoryId(string name)
		{
			if (this.actionCategories == null)
			{
				return -1;
			}
			int num = this.IndexOfActionCategory(name);
			if (num < 0)
			{
				return -1;
			}
			return this.actionCategories[num].id;
		}

		// Token: 0x06001B94 RID: 7060 RVA: 0x00082308 File Offset: 0x00080508
		public string GetActionCategoryNameById(int id)
		{
			if (this.actionCategories == null)
			{
				return string.Empty;
			}
			for (int i = 0; i < this.actionCategories.Count; i++)
			{
				if (this.actionCategories[i].id == id)
				{
					return this.actionCategories[i].name;
				}
			}
			return string.Empty;
		}

		// Token: 0x06001B95 RID: 7061 RVA: 0x00082364 File Offset: 0x00080564
		public int IndexOfActionCategory(int id)
		{
			if (this.actionCategories == null)
			{
				return -1;
			}
			for (int i = 0; i < this.actionCategories.Count; i++)
			{
				if (this.actionCategories[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001B96 RID: 7062 RVA: 0x000823A8 File Offset: 0x000805A8
		public int IndexOfActionCategory(string name)
		{
			if (name == null || name == string.Empty)
			{
				return -1;
			}
			if (this.actionCategories == null)
			{
				return -1;
			}
			for (int i = 0; i < this.actionCategories.Count; i++)
			{
				if (this.actionCategories[i].name.Equals(name, 5))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x000246D3 File Offset: 0x000228D3
		public int GetActionCategoryCount()
		{
			if (this.actionCategories == null)
			{
				return 0;
			}
			return this.actionCategories.Count;
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x000246EA File Offset: 0x000228EA
		public void AddInputBehavior()
		{
			this.inputBehaviors.Add(this.MpnJYasMVahwDZMDucTbgBUMHxIc());
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x000246FD File Offset: 0x000228FD
		public void InsertInputBehavior(int index)
		{
			if (index < 0 || index >= this.inputBehaviors.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.inputBehaviors.Insert(index, this.MpnJYasMVahwDZMDucTbgBUMHxIc());
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x00082404 File Offset: 0x00080604
		public void DeleteInputBehavior(int index)
		{
			if (this.inputBehaviors == null || index < 0 || index >= this.inputBehaviors.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int id = this.inputBehaviors[index].id;
			if (this.actions != null)
			{
				for (int i = 0; i < this.actions.Count; i++)
				{
					if (this.actions[i].behaviorId == id)
					{
						this.actions[i].behaviorId = 0;
					}
				}
			}
			this.inputBehaviors.RemoveAt(index);
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x0002472E File Offset: 0x0002292E
		public bool ReorderInputBehavior(int index, bool offsetDown, bool offsetNow)
		{
			return ListTools.OffsetAtIndex<InputBehavior>(this.inputBehaviors, index, offsetDown, offsetNow);
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x00082498 File Offset: 0x00080698
		public void DuplicateInputBehavior(int index)
		{
			if (this.inputBehaviors == null || index < 0 || index >= this.inputBehaviors.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			InputBehavior inputBehavior = this.inputBehaviors[index].Clone();
			inputBehavior.id = this.GetNewInputBehaviorId();
			inputBehavior.name = StringTools.IterateName(inputBehavior.name, -1, this.GetInputBehaviorNames());
			if (index == this.inputBehaviors.Count - 1)
			{
				this.inputBehaviors.Add(inputBehavior);
				return;
			}
			this.inputBehaviors.Insert(index + 1, inputBehavior);
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x0008252C File Offset: 0x0008072C
		public string[] GetInputBehaviorNames()
		{
			if (this.inputBehaviors == null)
			{
				return null;
			}
			string[] array = new string[this.inputBehaviors.Count];
			for (int i = 0; i < this.inputBehaviors.Count; i++)
			{
				array[i] = this.inputBehaviors[i].name;
			}
			return array;
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x00082580 File Offset: 0x00080780
		public int[] GetInputBehaviorIds()
		{
			if (this.inputBehaviors == null)
			{
				return null;
			}
			int[] array = new int[this.inputBehaviors.Count];
			for (int i = 0; i < this.inputBehaviors.Count; i++)
			{
				array[i] = this.inputBehaviors[i].id;
			}
			return array;
		}

		// Token: 0x06001B9F RID: 7071 RVA: 0x0002473E File Offset: 0x0002293E
		public InputBehavior GetInputBehavior(int index)
		{
			if (this.inputBehaviors == null || index < 0 || index >= this.inputBehaviors.Count)
			{
				return null;
			}
			return this.inputBehaviors[index];
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x000825D4 File Offset: 0x000807D4
		public InputBehavior GetInputBehavior(string name)
		{
			if (this.inputBehaviors == null)
			{
				return null;
			}
			int num = this.IndexOfInputBehavior(name);
			if (num < 0)
			{
				return null;
			}
			return this.inputBehaviors[num];
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x00082608 File Offset: 0x00080808
		public InputBehavior GetInputBehaviorById(int id)
		{
			if (this.inputBehaviors == null)
			{
				return null;
			}
			for (int i = 0; i < this.inputBehaviors.Count; i++)
			{
				if (this.inputBehaviors[i].id == id)
				{
					return this.inputBehaviors[i];
				}
			}
			return null;
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x00082658 File Offset: 0x00080858
		public int GetInputBehaviorId(string name)
		{
			if (this.inputBehaviors == null)
			{
				return -1;
			}
			int num = this.IndexOfInputBehavior(name);
			if (num < 0)
			{
				return -1;
			}
			return this.inputBehaviors[num].id;
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x00082690 File Offset: 0x00080890
		public int IndexOfInputBehavior(int id)
		{
			if (this.inputBehaviors == null)
			{
				return -1;
			}
			for (int i = 0; i < this.inputBehaviors.Count; i++)
			{
				if (this.inputBehaviors[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x000826D4 File Offset: 0x000808D4
		public int IndexOfInputBehavior(string name)
		{
			if (this.inputBehaviors == null)
			{
				return -1;
			}
			if (name == null || name == string.Empty)
			{
				return -1;
			}
			for (int i = 0; i < this.inputBehaviors.Count; i++)
			{
				if (this.inputBehaviors[i].name.Equals(name, 5))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x00024768 File Offset: 0x00022968
		public void AddMapCategory()
		{
			this.mapCategories.Add(this.MzYadVWESkIXOjcpKEahvLZkSZwc());
		}

		// Token: 0x06001BA6 RID: 7078 RVA: 0x0002477B File Offset: 0x0002297B
		public void InsertMapCategory(int index)
		{
			if (index < 0 || index >= this.mapCategories.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.mapCategories.Insert(index, this.MzYadVWESkIXOjcpKEahvLZkSZwc());
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x00082730 File Offset: 0x00080930
		public void DeleteMapCategory(int index)
		{
			if (this.mapCategories == null || index < 0 || index >= this.mapCategories.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int id = this.mapCategories[index].id;
			if (this.joystickMaps != null)
			{
				for (int i = this.joystickMaps.Count - 1; i >= 0; i--)
				{
					if (this.joystickMaps[i].categoryId == id)
					{
						this.joystickMaps.RemoveAt(i);
					}
				}
			}
			if (this.keyboardMaps != null)
			{
				for (int j = this.keyboardMaps.Count - 1; j >= 0; j--)
				{
					if (this.keyboardMaps[j].categoryId == id)
					{
						this.keyboardMaps.RemoveAt(j);
					}
				}
			}
			if (this.mouseMaps != null)
			{
				for (int k = this.mouseMaps.Count - 1; k >= 0; k--)
				{
					if (this.mouseMaps[k].categoryId == id)
					{
						this.mouseMaps.RemoveAt(k);
					}
				}
			}
			if (this.customControllerMaps != null)
			{
				for (int l = this.customControllerMaps.Count - 1; l >= 0; l--)
				{
					if (this.customControllerMaps[l].categoryId == id)
					{
						this.customControllerMaps.RemoveAt(l);
					}
				}
			}
			if (this.mapCategories != null)
			{
				for (int m = 0; m < this.mapCategories.Count; m++)
				{
					InputMapCategory inputMapCategory = this.mapCategories[m];
					if (inputMapCategory.checkConflictsCategoryIds != null)
					{
						for (int n = 0; n < inputMapCategory.checkConflictsCategoryIds.Count; n++)
						{
							if (inputMapCategory.checkConflictsCategoryIds[n] == id)
							{
								inputMapCategory.checkConflictsCategoryIds.RemoveAt(n);
							}
						}
					}
				}
			}
			if (this.players != null)
			{
				Action<List<Player_Editor.Mapping>, int> action = new Action<List<Player_Editor.Mapping>, int>(UserData.gPxvNcDcTYgqvbfzdxhjlHRRdliD.<>9.XsZeQPufJbHkBYphsNdsJhkTiBVK);
				for (int num = 0; num < this.players.Count; num++)
				{
					Player_Editor player_Editor = this.players[num];
					if (player_Editor != null)
					{
						action.Invoke(player_Editor.defaultKeyboardMaps, id);
						action.Invoke(player_Editor.defaultMouseMaps, id);
						action.Invoke(player_Editor.defaultJoystickMaps, id);
						action.Invoke(player_Editor.defaultCustomControllerMaps, id);
					}
				}
			}
			this.mapCategories.RemoveAt(index);
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x000247AC File Offset: 0x000229AC
		public bool ReorderMapCategory(int index, bool offsetDown, bool offsetNow)
		{
			return ListTools.OffsetAtIndex<InputMapCategory>(this.mapCategories, index, offsetDown, offsetNow);
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x00082990 File Offset: 0x00080B90
		public void DuplicateMapCategory(int index, bool duplicateMaps)
		{
			if (this.mapCategories == null || index < 0 || index >= this.mapCategories.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			InputMapCategory inputMapCategory = new InputMapCategory(this.mapCategories[index]);
			inputMapCategory.id = this.GetNewMapCategoryId();
			inputMapCategory.name = StringTools.IterateName(inputMapCategory.name, -1, this.GetMapCategoryNames());
			if (index == this.mapCategories.Count - 1)
			{
				this.mapCategories.Add(inputMapCategory);
			}
			else
			{
				this.mapCategories.Insert(index + 1, inputMapCategory);
			}
			if (duplicateMaps)
			{
				int id = inputMapCategory.id;
				int id2 = this.mapCategories[index].id;
				if (this.joystickMaps != null)
				{
					for (int i = this.joystickMaps.Count - 1; i >= 0; i--)
					{
						if (this.joystickMaps[i].categoryId == id2)
						{
							int num = this.DuplicateJoystickMap(i);
							if (num >= 0)
							{
								this.joystickMaps[num].categoryId = id;
							}
						}
					}
				}
				if (this.keyboardMaps != null)
				{
					for (int j = this.keyboardMaps.Count - 1; j >= 0; j--)
					{
						if (this.keyboardMaps[j].categoryId == id2)
						{
							int num2 = this.DuplicateKeyboardMap(j);
							if (num2 >= 0)
							{
								this.keyboardMaps[num2].categoryId = id;
							}
						}
					}
				}
				if (this.mouseMaps != null)
				{
					for (int k = this.mouseMaps.Count - 1; k >= 0; k--)
					{
						if (this.mouseMaps[k].categoryId == id2)
						{
							int num3 = this.DuplicateMouseMap(k);
							if (num3 >= 0)
							{
								this.mouseMaps[num3].categoryId = id;
							}
						}
					}
				}
				if (this.customControllerMaps != null)
				{
					for (int l = this.customControllerMaps.Count - 1; l >= 0; l--)
					{
						if (this.customControllerMaps[l].categoryId == id2)
						{
							int num4 = this.DuplicateCustomControllerMap(l);
							if (num4 >= 0)
							{
								this.customControllerMaps[num4].categoryId = id;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x00082BAC File Offset: 0x00080DAC
		public int GetMapCategoryMapCount(int id)
		{
			if (this.mapCategories == null)
			{
				return 0;
			}
			int num = 0;
			if (this.joystickMaps != null)
			{
				for (int i = 0; i < this.joystickMaps.Count; i++)
				{
					if (this.joystickMaps[i].categoryId == id)
					{
						num++;
					}
				}
			}
			if (this.keyboardMaps != null)
			{
				for (int j = 0; j < this.keyboardMaps.Count; j++)
				{
					if (this.keyboardMaps[j].categoryId == id)
					{
						num++;
					}
				}
			}
			if (this.mouseMaps != null)
			{
				for (int k = 0; k < this.mouseMaps.Count; k++)
				{
					if (this.mouseMaps[k].categoryId == id)
					{
						num++;
					}
				}
			}
			if (this.customControllerMaps != null)
			{
				for (int l = 0; l < this.customControllerMaps.Count; l++)
				{
					if (this.customControllerMaps[l].categoryId == id)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x00082CA4 File Offset: 0x00080EA4
		public int GetMapCategoryIndex(int id)
		{
			if (this.mapCategories == null)
			{
				return 0;
			}
			for (int i = 0; i < this.mapCategories.Count; i++)
			{
				if (this.mapCategories[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x00082CE8 File Offset: 0x00080EE8
		public string[] GetMapCategoryNames()
		{
			if (this.mapCategories == null)
			{
				return null;
			}
			string[] array = new string[this.mapCategories.Count];
			for (int i = 0; i < this.mapCategories.Count; i++)
			{
				array[i] = this.mapCategories[i].name;
			}
			return array;
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x00082D3C File Offset: 0x00080F3C
		public int[] GetMapCategoryIds()
		{
			if (this.mapCategories == null)
			{
				return null;
			}
			int[] array = new int[this.mapCategories.Count];
			for (int i = 0; i < this.mapCategories.Count; i++)
			{
				array[i] = this.mapCategories[i].id;
			}
			return array;
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x000247BC File Offset: 0x000229BC
		public InputMapCategory GetMapCategory(int index)
		{
			if (this.mapCategories == null || index < 0 || index >= this.mapCategories.Count)
			{
				return null;
			}
			return this.mapCategories[index];
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x00082D90 File Offset: 0x00080F90
		public InputMapCategory GetMapCategory(string name)
		{
			if (this.mapCategories == null)
			{
				return null;
			}
			int num = this.IndexOfMapCategory(name);
			if (num < 0)
			{
				return null;
			}
			return this.mapCategories[num];
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x00082DC4 File Offset: 0x00080FC4
		public InputMapCategory GetMapCategoryById(int id)
		{
			if (this.mapCategories == null)
			{
				return null;
			}
			for (int i = 0; i < this.mapCategories.Count; i++)
			{
				if (this.mapCategories[i].id == id)
				{
					return this.mapCategories[i];
				}
			}
			return null;
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x00082E14 File Offset: 0x00081014
		public int GetMapCategoryId(string name)
		{
			if (this.mapCategories == null)
			{
				return -1;
			}
			int num = this.IndexOfMapCategory(name);
			if (num < 0)
			{
				return -1;
			}
			return this.mapCategories[num].id;
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x00082E4C File Offset: 0x0008104C
		public string GetMapCategoryNameById(int id)
		{
			if (this.mapCategories == null)
			{
				return string.Empty;
			}
			for (int i = 0; i < this.mapCategories.Count; i++)
			{
				if (this.mapCategories[i].id == id)
				{
					return this.mapCategories[i].name;
				}
			}
			return string.Empty;
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x00082EA8 File Offset: 0x000810A8
		public int IndexOfMapCategory(int id)
		{
			if (this.mapCategories == null)
			{
				return -1;
			}
			for (int i = 0; i < this.mapCategories.Count; i++)
			{
				if (this.mapCategories[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x00082EEC File Offset: 0x000810EC
		public int IndexOfMapCategory(string name)
		{
			if (name == null || name == string.Empty)
			{
				return -1;
			}
			if (this.mapCategories == null)
			{
				return -1;
			}
			for (int i = 0; i < this.mapCategories.Count; i++)
			{
				if (this.mapCategories[i].name.Equals(name, 5))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x000247E6 File Offset: 0x000229E6
		public string[] GetLayoutNames(ControllerType controllerType)
		{
			switch (controllerType)
			{
			case ControllerType.Keyboard:
				return this.GetKeyboardLayoutNames();
			case ControllerType.Mouse:
				return this.GetMouseLayoutNames();
			case ControllerType.Joystick:
				return this.GetJoystickLayoutNames();
			default:
				if (controllerType != ControllerType.Custom)
				{
					throw new NotImplementedException();
				}
				return this.GetCustomControllerLayoutNames();
			}
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x00024822 File Offset: 0x00022A22
		public int[] GetLayoutIds(ControllerType controllerType)
		{
			switch (controllerType)
			{
			case ControllerType.Keyboard:
				return this.GetKeyboardLayoutIds();
			case ControllerType.Mouse:
				return this.GetMouseLayoutIds();
			case ControllerType.Joystick:
				return this.GetJoystickLayoutIds();
			default:
				if (controllerType != ControllerType.Custom)
				{
					throw new NotImplementedException();
				}
				return this.GetCustomControllerLayoutIds();
			}
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x0002485E File Offset: 0x00022A5E
		public void AddJoystickLayout()
		{
			this.joystickLayouts.Add(this.HUaEokegjCjYXshXNYucFvUPahVQA());
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x00024871 File Offset: 0x00022A71
		public void InsertJoystickLayout(int index)
		{
			if (index < 0 || index >= this.joystickLayouts.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.joystickLayouts.Insert(index, this.HUaEokegjCjYXshXNYucFvUPahVQA());
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x00082F48 File Offset: 0x00081148
		public void DeleteJoystickLayout(int index)
		{
			if (this.joystickLayouts == null || index < 0 || index >= this.joystickLayouts.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int id = this.joystickLayouts[index].id;
			if (this.joystickMaps != null)
			{
				for (int i = this.joystickMaps.Count - 1; i >= 0; i--)
				{
					if (this.joystickMaps[i].layoutId == id)
					{
						this.joystickMaps.RemoveAt(i);
					}
				}
			}
			if (this.players != null)
			{
				Action<List<Player_Editor.Mapping>, int> action = new Action<List<Player_Editor.Mapping>, int>(UserData.gPxvNcDcTYgqvbfzdxhjlHRRdliD.<>9.ifwakXJgmTqciLAiCcXKXxEvpMBD);
				for (int j = 0; j < this.players.Count; j++)
				{
					Player_Editor player_Editor = this.players[j];
					if (player_Editor != null)
					{
						action.Invoke(player_Editor.defaultJoystickMaps, id);
					}
				}
			}
			this.joystickLayouts.RemoveAt(index);
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x000248A2 File Offset: 0x00022AA2
		public bool ReorderJoystickLayout(int index, bool offsetDown, bool offsetNow)
		{
			return ListTools.OffsetAtIndex<InputLayout>(this.joystickLayouts, index, offsetDown, offsetNow);
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x00083038 File Offset: 0x00081238
		public void DuplicateJoystickLayout(int index, bool duplicateMaps)
		{
			if (this.joystickLayouts == null || index < 0 || index >= this.joystickLayouts.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			InputLayout inputLayout = this.joystickLayouts[index].Clone();
			inputLayout.id = this.GetNewJoystickLayoutId();
			inputLayout.name = StringTools.IterateName(inputLayout.name, -1, this.GetJoystickLayoutNames());
			if (index == this.joystickLayouts.Count - 1)
			{
				this.joystickLayouts.Add(inputLayout);
			}
			else
			{
				this.joystickLayouts.Insert(index + 1, inputLayout);
			}
			if (duplicateMaps)
			{
				int id = inputLayout.id;
				int id2 = this.joystickLayouts[index].id;
				if (this.joystickMaps != null)
				{
					for (int i = this.joystickMaps.Count - 1; i >= 0; i--)
					{
						if (this.joystickMaps[i].layoutId == id2)
						{
							int num = this.DuplicateJoystickMap(i);
							if (num >= 0)
							{
								this.joystickMaps[num].layoutId = id;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x00083140 File Offset: 0x00081340
		public int GetJoystickLayoutMapCount(int id)
		{
			if (this.joystickLayouts == null)
			{
				return 0;
			}
			int num = 0;
			if (this.joystickMaps != null)
			{
				for (int i = 0; i < this.joystickMaps.Count; i++)
				{
					if (this.joystickMaps[i].layoutId == id)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x00083190 File Offset: 0x00081390
		public int GetJoystickLayoutIndex(int id)
		{
			if (this.joystickLayouts == null)
			{
				return 0;
			}
			for (int i = 0; i < this.joystickLayouts.Count; i++)
			{
				if (this.joystickLayouts[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BBE RID: 7102 RVA: 0x000831D4 File Offset: 0x000813D4
		public string[] GetJoystickLayoutNames()
		{
			if (this.joystickLayouts == null)
			{
				return null;
			}
			string[] array = new string[this.joystickLayouts.Count];
			for (int i = 0; i < this.joystickLayouts.Count; i++)
			{
				array[i] = this.joystickLayouts[i].name;
			}
			return array;
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x00083228 File Offset: 0x00081428
		public int[] GetJoystickLayoutIds()
		{
			if (this.joystickLayouts == null)
			{
				return null;
			}
			int[] array = new int[this.joystickLayouts.Count];
			for (int i = 0; i < this.joystickLayouts.Count; i++)
			{
				array[i] = this.joystickLayouts[i].id;
			}
			return array;
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x000248B2 File Offset: 0x00022AB2
		public InputLayout GetJoystickLayout(int index)
		{
			if (this.joystickLayouts == null || index < 0 || index >= this.joystickLayouts.Count)
			{
				return null;
			}
			return this.joystickLayouts[index];
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x0008327C File Offset: 0x0008147C
		public InputLayout GetJoystickLayout(string name)
		{
			if (this.joystickLayouts == null)
			{
				return null;
			}
			int num = this.IndexOfJoystickLayout(name);
			if (num < 0)
			{
				return null;
			}
			return this.joystickLayouts[num];
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x000832B0 File Offset: 0x000814B0
		public InputLayout GetJoystickLayoutById(int id)
		{
			if (this.joystickLayouts == null)
			{
				return null;
			}
			int num = this.IndexOfJoystickLayout(id);
			if (num < 0)
			{
				return null;
			}
			return this.joystickLayouts[num];
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x000832E4 File Offset: 0x000814E4
		public int GetJoystickLayoutId(string name)
		{
			if (this.joystickLayouts == null)
			{
				return -1;
			}
			int num = this.IndexOfJoystickLayout(name);
			if (num < 0)
			{
				return -1;
			}
			return this.joystickLayouts[num].id;
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x0008331C File Offset: 0x0008151C
		public int IndexOfJoystickLayout(int id)
		{
			if (this.joystickLayouts == null)
			{
				return -1;
			}
			for (int i = 0; i < this.joystickLayouts.Count; i++)
			{
				if (this.joystickLayouts[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x00083360 File Offset: 0x00081560
		public int IndexOfJoystickLayout(string name)
		{
			if (name == null || name == string.Empty)
			{
				return -1;
			}
			if (this.joystickLayouts == null)
			{
				return -1;
			}
			for (int i = 0; i < this.joystickLayouts.Count; i++)
			{
				if (this.joystickLayouts[i].name.Equals(name, 5))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x000833BC File Offset: 0x000815BC
		public string GetJoystickLayoutNameById(int id)
		{
			if (this.joystickLayouts != null)
			{
				for (int i = 0; i < this.joystickLayouts.Count; i++)
				{
					if (this.joystickLayouts[i].id == id)
					{
						return this.joystickLayouts[i].name;
					}
				}
			}
			return "Unknown";
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x000248DC File Offset: 0x00022ADC
		public void AddKeyboardLayout()
		{
			this.keyboardLayouts.Add(this.cqBQnIYvHLiyhvhbOzdiOdSETexG());
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x000248EF File Offset: 0x00022AEF
		public void InsertKeyboardLayout(int index)
		{
			if (index < 0 || index >= this.keyboardLayouts.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.keyboardLayouts.Insert(index, this.cqBQnIYvHLiyhvhbOzdiOdSETexG());
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x00083414 File Offset: 0x00081614
		public void DeleteKeyboardLayout(int index)
		{
			if (this.keyboardLayouts == null || index < 0 || index >= this.keyboardLayouts.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int id = this.keyboardLayouts[index].id;
			if (this.keyboardMaps != null)
			{
				for (int i = this.keyboardMaps.Count - 1; i >= 0; i--)
				{
					if (this.keyboardMaps[i].layoutId == id)
					{
						this.keyboardMaps.RemoveAt(i);
					}
				}
			}
			if (this.players != null)
			{
				Action<List<Player_Editor.Mapping>, int> action = new Action<List<Player_Editor.Mapping>, int>(UserData.gPxvNcDcTYgqvbfzdxhjlHRRdliD.<>9.YRscTTMADYHgbGrgLjFINivwhZqhA);
				for (int j = 0; j < this.players.Count; j++)
				{
					Player_Editor player_Editor = this.players[j];
					if (player_Editor != null)
					{
						action.Invoke(player_Editor.defaultKeyboardMaps, id);
					}
				}
			}
			this.keyboardLayouts.RemoveAt(index);
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x00024920 File Offset: 0x00022B20
		public bool ReorderKeyboardLayout(int index, bool offsetDown, bool offsetNow)
		{
			return ListTools.OffsetAtIndex<InputLayout>(this.keyboardLayouts, index, offsetDown, offsetNow);
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x00083504 File Offset: 0x00081704
		public void DuplicateKeyboardLayout(int index, bool duplicateMaps)
		{
			if (this.keyboardLayouts == null || index < 0 || index >= this.keyboardLayouts.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			InputLayout inputLayout = this.keyboardLayouts[index].Clone();
			inputLayout.id = this.GetNewKeyboardLayoutId();
			inputLayout.name = StringTools.IterateName(inputLayout.name, -1, this.GetKeyboardLayoutNames());
			if (index == this.keyboardLayouts.Count - 1)
			{
				this.keyboardLayouts.Add(inputLayout);
			}
			else
			{
				this.keyboardLayouts.Insert(index + 1, inputLayout);
			}
			if (duplicateMaps)
			{
				int id = inputLayout.id;
				int id2 = this.keyboardLayouts[index].id;
				if (this.keyboardMaps != null)
				{
					for (int i = this.keyboardMaps.Count - 1; i >= 0; i--)
					{
						if (this.keyboardMaps[i].layoutId == id2)
						{
							int num = this.DuplicateKeyboardMap(i);
							if (num >= 0)
							{
								this.keyboardMaps[num].layoutId = id;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x0008360C File Offset: 0x0008180C
		public int GetKeyboardLayoutMapCount(int id)
		{
			if (this.keyboardLayouts == null)
			{
				return 0;
			}
			int num = 0;
			if (this.keyboardMaps != null)
			{
				for (int i = 0; i < this.keyboardMaps.Count; i++)
				{
					if (this.keyboardMaps[i].layoutId == id)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x0008365C File Offset: 0x0008185C
		public int GetKeyboardLayoutIndex(int id)
		{
			if (this.keyboardLayouts == null)
			{
				return 0;
			}
			for (int i = 0; i < this.keyboardLayouts.Count; i++)
			{
				if (this.keyboardLayouts[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x000836A0 File Offset: 0x000818A0
		public string[] GetKeyboardLayoutNames()
		{
			if (this.keyboardLayouts == null)
			{
				return null;
			}
			string[] array = new string[this.keyboardLayouts.Count];
			for (int i = 0; i < this.keyboardLayouts.Count; i++)
			{
				array[i] = this.keyboardLayouts[i].name;
			}
			return array;
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x000836F4 File Offset: 0x000818F4
		public int[] GetKeyboardLayoutIds()
		{
			if (this.keyboardLayouts == null)
			{
				return null;
			}
			int[] array = new int[this.keyboardLayouts.Count];
			for (int i = 0; i < this.keyboardLayouts.Count; i++)
			{
				array[i] = this.keyboardLayouts[i].id;
			}
			return array;
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x00024930 File Offset: 0x00022B30
		public InputLayout GetKeyboardLayout(int index)
		{
			if (this.keyboardLayouts == null || index < 0 || index >= this.keyboardLayouts.Count)
			{
				return null;
			}
			return this.keyboardLayouts[index];
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x00083748 File Offset: 0x00081948
		public InputLayout GetKeyboardLayout(string name)
		{
			if (this.keyboardLayouts == null)
			{
				return null;
			}
			int num = this.IndexOfKeyboardLayout(name);
			if (num < 0)
			{
				return null;
			}
			return this.keyboardLayouts[num];
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x0008377C File Offset: 0x0008197C
		public InputLayout GetKeyboardLayoutById(int id)
		{
			if (this.keyboardLayouts == null)
			{
				return null;
			}
			int num = this.IndexOfKeyboardLayout(id);
			if (num < 0)
			{
				return null;
			}
			return this.keyboardLayouts[num];
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x000837B0 File Offset: 0x000819B0
		public int GetKeyboardLayoutId(string name)
		{
			if (this.keyboardLayouts == null)
			{
				return -1;
			}
			int num = this.IndexOfKeyboardLayout(name);
			if (num < 0)
			{
				return -1;
			}
			return this.keyboardLayouts[num].id;
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x000837E8 File Offset: 0x000819E8
		public int IndexOfKeyboardLayout(int id)
		{
			if (this.keyboardLayouts == null)
			{
				return -1;
			}
			for (int i = 0; i < this.keyboardLayouts.Count; i++)
			{
				if (this.keyboardLayouts[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x0008382C File Offset: 0x00081A2C
		public int IndexOfKeyboardLayout(string name)
		{
			if (name == null || name == string.Empty)
			{
				return -1;
			}
			if (this.keyboardLayouts == null)
			{
				return -1;
			}
			for (int i = 0; i < this.keyboardLayouts.Count; i++)
			{
				if (this.keyboardLayouts[i].name.Equals(name, 5))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BD6 RID: 7126 RVA: 0x00083888 File Offset: 0x00081A88
		public string GetKeyboardLayoutNameById(int id)
		{
			if (this.keyboardLayouts != null)
			{
				for (int i = 0; i < this.keyboardLayouts.Count; i++)
				{
					if (this.keyboardLayouts[i].id == id)
					{
						return this.keyboardLayouts[i].name;
					}
				}
			}
			return "Unknown";
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x0002495A File Offset: 0x00022B5A
		public void AddMouseLayout()
		{
			this.mouseLayouts.Add(this.COSZPdLtdZIvDMVuFLmhiggfDdTQ());
		}

		// Token: 0x06001BD8 RID: 7128 RVA: 0x0002496D File Offset: 0x00022B6D
		public void InsertMouseLayout(int index)
		{
			if (index < 0 || index >= this.mouseLayouts.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.mouseLayouts.Insert(index, this.COSZPdLtdZIvDMVuFLmhiggfDdTQ());
		}

		// Token: 0x06001BD9 RID: 7129 RVA: 0x000838E0 File Offset: 0x00081AE0
		public void DeleteMouseLayout(int index)
		{
			if (this.mouseLayouts == null || index < 0 || index >= this.mouseLayouts.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int id = this.mouseLayouts[index].id;
			if (this.mouseMaps != null)
			{
				for (int i = this.mouseMaps.Count - 1; i >= 0; i--)
				{
					if (this.mouseMaps[i].layoutId == id)
					{
						this.mouseMaps.RemoveAt(i);
					}
				}
			}
			if (this.players != null)
			{
				Action<List<Player_Editor.Mapping>, int> action = new Action<List<Player_Editor.Mapping>, int>(UserData.gPxvNcDcTYgqvbfzdxhjlHRRdliD.<>9.QzpQsFTJnHjXasdcuERpqTWOzJNx);
				for (int j = 0; j < this.players.Count; j++)
				{
					Player_Editor player_Editor = this.players[j];
					if (player_Editor != null)
					{
						action.Invoke(player_Editor.defaultMouseMaps, id);
					}
				}
			}
			this.mouseLayouts.RemoveAt(index);
		}

		// Token: 0x06001BDA RID: 7130 RVA: 0x0002499E File Offset: 0x00022B9E
		public bool ReorderMouseLayout(int index, bool offsetDown, bool offsetNow)
		{
			return ListTools.OffsetAtIndex<InputLayout>(this.mouseLayouts, index, offsetDown, offsetNow);
		}

		// Token: 0x06001BDB RID: 7131 RVA: 0x000839D0 File Offset: 0x00081BD0
		public void DuplicateMouseLayout(int index, bool duplicateMaps)
		{
			if (this.mouseLayouts == null || index < 0 || index >= this.mouseLayouts.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			InputLayout inputLayout = this.mouseLayouts[index].Clone();
			inputLayout.id = this.GetNewMouseLayoutId();
			inputLayout.name = StringTools.IterateName(inputLayout.name, -1, this.GetMouseLayoutNames());
			if (index == this.mouseLayouts.Count - 1)
			{
				this.mouseLayouts.Add(inputLayout);
			}
			else
			{
				this.mouseLayouts.Insert(index + 1, inputLayout);
			}
			if (duplicateMaps)
			{
				int id = inputLayout.id;
				int id2 = this.mouseLayouts[index].id;
				if (this.mouseMaps != null)
				{
					for (int i = this.mouseMaps.Count - 1; i >= 0; i--)
					{
						if (this.mouseMaps[i].layoutId == id2)
						{
							int num = this.DuplicateMouseMap(i);
							if (num >= 0)
							{
								this.mouseMaps[num].layoutId = id;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x00083AD8 File Offset: 0x00081CD8
		public int GetMouseLayoutMapCount(int id)
		{
			if (this.mouseLayouts == null)
			{
				return 0;
			}
			int num = 0;
			if (this.mouseMaps != null)
			{
				for (int i = 0; i < this.mouseMaps.Count; i++)
				{
					if (this.mouseMaps[i].layoutId == id)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x00083B28 File Offset: 0x00081D28
		public int GetMouseLayoutIndex(int id)
		{
			if (this.mouseLayouts == null)
			{
				return 0;
			}
			for (int i = 0; i < this.mouseLayouts.Count; i++)
			{
				if (this.mouseLayouts[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x00083B6C File Offset: 0x00081D6C
		public string[] GetMouseLayoutNames()
		{
			if (this.mouseLayouts == null)
			{
				return null;
			}
			string[] array = new string[this.mouseLayouts.Count];
			for (int i = 0; i < this.mouseLayouts.Count; i++)
			{
				array[i] = this.mouseLayouts[i].name;
			}
			return array;
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x00083BC0 File Offset: 0x00081DC0
		public int[] GetMouseLayoutIds()
		{
			if (this.mouseLayouts == null)
			{
				return null;
			}
			int[] array = new int[this.mouseLayouts.Count];
			for (int i = 0; i < this.mouseLayouts.Count; i++)
			{
				array[i] = this.mouseLayouts[i].id;
			}
			return array;
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x000249AE File Offset: 0x00022BAE
		public InputLayout GetMouseLayout(int index)
		{
			if (this.mouseLayouts == null || index < 0 || index >= this.mouseLayouts.Count)
			{
				return null;
			}
			return this.mouseLayouts[index];
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x00083C14 File Offset: 0x00081E14
		public InputLayout GetMouseLayout(string name)
		{
			if (this.mouseLayouts == null)
			{
				return null;
			}
			int num = this.IndexOfMouseLayout(name);
			if (num < 0)
			{
				return null;
			}
			return this.mouseLayouts[num];
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x00083C48 File Offset: 0x00081E48
		public InputLayout GetMouseLayoutById(int id)
		{
			if (this.mouseLayouts == null)
			{
				return null;
			}
			int num = this.IndexOfMouseLayout(id);
			if (num < 0)
			{
				return null;
			}
			return this.mouseLayouts[num];
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x00083C7C File Offset: 0x00081E7C
		public int GetMouseLayoutId(string name)
		{
			if (this.mouseLayouts == null)
			{
				return -1;
			}
			int num = this.IndexOfMouseLayout(name);
			if (num < 0)
			{
				return -1;
			}
			return this.mouseLayouts[num].id;
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x00083CB4 File Offset: 0x00081EB4
		public int IndexOfMouseLayout(int id)
		{
			if (this.mouseLayouts == null)
			{
				return -1;
			}
			for (int i = 0; i < this.mouseLayouts.Count; i++)
			{
				if (this.mouseLayouts[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x00083CF8 File Offset: 0x00081EF8
		public int IndexOfMouseLayout(string name)
		{
			if (name == null || name == string.Empty)
			{
				return -1;
			}
			if (this.mouseLayouts == null)
			{
				return -1;
			}
			for (int i = 0; i < this.mouseLayouts.Count; i++)
			{
				if (this.mouseLayouts[i].name.Equals(name, 5))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x00083D54 File Offset: 0x00081F54
		public string GetMouseLayoutNameById(int id)
		{
			if (this.mouseLayouts != null)
			{
				for (int i = 0; i < this.mouseLayouts.Count; i++)
				{
					if (this.mouseLayouts[i].id == id)
					{
						return this.mouseLayouts[i].name;
					}
				}
			}
			return "Unknown";
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x000249D8 File Offset: 0x00022BD8
		public void AddCustomControllerLayout()
		{
			this.customControllerLayouts.Add(this.RwSRWGZkottcSkjQXwNmKjfYGVUG());
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x000249EB File Offset: 0x00022BEB
		public void InsertCustomControllerLayout(int index)
		{
			if (index < 0 || index >= this.customControllerLayouts.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.customControllerLayouts.Insert(index, this.RwSRWGZkottcSkjQXwNmKjfYGVUG());
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x00083DAC File Offset: 0x00081FAC
		public void DeleteCustomControllerLayout(int index)
		{
			if (this.customControllerLayouts == null || index < 0 || index >= this.customControllerLayouts.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int id = this.customControllerLayouts[index].id;
			if (this.customControllerMaps != null)
			{
				for (int i = this.customControllerMaps.Count - 1; i >= 0; i--)
				{
					if (this.customControllerMaps[i].layoutId == id)
					{
						this.customControllerMaps.RemoveAt(i);
					}
				}
			}
			if (this.players != null)
			{
				Action<List<Player_Editor.Mapping>, int> action = new Action<List<Player_Editor.Mapping>, int>(UserData.gPxvNcDcTYgqvbfzdxhjlHRRdliD.<>9.EcywhFJYOamkeSYOQgkmMVLpzEXH);
				for (int j = 0; j < this.players.Count; j++)
				{
					Player_Editor player_Editor = this.players[j];
					if (player_Editor != null)
					{
						action.Invoke(player_Editor.defaultCustomControllerMaps, id);
					}
				}
			}
			this.customControllerLayouts.RemoveAt(index);
		}

		// Token: 0x06001BEA RID: 7146 RVA: 0x00024A1C File Offset: 0x00022C1C
		public bool ReorderCustomControllerLayout(int index, bool offsetDown, bool offsetNow)
		{
			return ListTools.OffsetAtIndex<InputLayout>(this.customControllerLayouts, index, offsetDown, offsetNow);
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x00083E9C File Offset: 0x0008209C
		public void DuplicateCustomControllerLayout(int index, bool duplicateMaps)
		{
			if (this.customControllerLayouts == null || index < 0 || index >= this.customControllerLayouts.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			InputLayout inputLayout = this.customControllerLayouts[index].Clone();
			inputLayout.id = this.GetNewCustomControllerLayoutId();
			inputLayout.name = StringTools.IterateName(inputLayout.name, -1, this.GetCustomControllerLayoutNames());
			if (index == this.customControllerLayouts.Count - 1)
			{
				this.customControllerLayouts.Add(inputLayout);
			}
			else
			{
				this.customControllerLayouts.Insert(index + 1, inputLayout);
			}
			if (duplicateMaps)
			{
				int id = inputLayout.id;
				int id2 = this.customControllerLayouts[index].id;
				if (this.customControllerMaps != null)
				{
					for (int i = this.customControllerMaps.Count - 1; i >= 0; i--)
					{
						if (this.customControllerMaps[i].layoutId == id2)
						{
							int num = this.DuplicateCustomControllerMap(i);
							if (num >= 0)
							{
								this.customControllerMaps[num].layoutId = id;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x00083FA4 File Offset: 0x000821A4
		public int GetCustomControllerLayoutMapCount(int id)
		{
			if (this.customControllerLayouts == null)
			{
				return 0;
			}
			int num = 0;
			if (this.customControllerMaps != null)
			{
				for (int i = 0; i < this.customControllerMaps.Count; i++)
				{
					if (this.customControllerMaps[i].layoutId == id)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x00083FF4 File Offset: 0x000821F4
		public int GetCustomControllerLayoutIndex(int id)
		{
			if (this.customControllerLayouts == null)
			{
				return 0;
			}
			for (int i = 0; i < this.customControllerLayouts.Count; i++)
			{
				if (this.customControllerLayouts[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x00084038 File Offset: 0x00082238
		public string[] GetCustomControllerLayoutNames()
		{
			if (this.customControllerLayouts == null)
			{
				return null;
			}
			string[] array = new string[this.customControllerLayouts.Count];
			for (int i = 0; i < this.customControllerLayouts.Count; i++)
			{
				array[i] = this.customControllerLayouts[i].name;
			}
			return array;
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x0008408C File Offset: 0x0008228C
		public int[] GetCustomControllerLayoutIds()
		{
			if (this.customControllerLayouts == null)
			{
				return null;
			}
			int[] array = new int[this.customControllerLayouts.Count];
			for (int i = 0; i < this.customControllerLayouts.Count; i++)
			{
				array[i] = this.customControllerLayouts[i].id;
			}
			return array;
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x00024A2C File Offset: 0x00022C2C
		public InputLayout GetCustomControllerLayout(int index)
		{
			if (this.customControllerLayouts == null || index < 0 || index >= this.customControllerLayouts.Count)
			{
				return null;
			}
			return this.customControllerLayouts[index];
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x000840E0 File Offset: 0x000822E0
		public InputLayout GetCustomControllerLayout(string name)
		{
			if (this.customControllerLayouts == null)
			{
				return null;
			}
			int num = this.IndexOfCustomControllerLayout(name);
			if (num < 0)
			{
				return null;
			}
			return this.customControllerLayouts[num];
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x00084114 File Offset: 0x00082314
		public InputLayout GetCustomControllerLayoutById(int id)
		{
			if (this.customControllerLayouts == null)
			{
				return null;
			}
			int num = this.IndexOfCustomControllerLayout(id);
			if (num < 0)
			{
				return null;
			}
			return this.customControllerLayouts[num];
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x00084148 File Offset: 0x00082348
		public int GetCustomControllerLayoutId(string name)
		{
			if (this.customControllerLayouts == null)
			{
				return -1;
			}
			int num = this.IndexOfCustomControllerLayout(name);
			if (num < 0)
			{
				return -1;
			}
			return this.customControllerLayouts[num].id;
		}

		// Token: 0x06001BF4 RID: 7156 RVA: 0x00084180 File Offset: 0x00082380
		public int IndexOfCustomControllerLayout(int id)
		{
			if (this.customControllerLayouts == null)
			{
				return -1;
			}
			for (int i = 0; i < this.customControllerLayouts.Count; i++)
			{
				if (this.customControllerLayouts[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x000841C4 File Offset: 0x000823C4
		public int IndexOfCustomControllerLayout(string name)
		{
			if (name == null || name == string.Empty)
			{
				return -1;
			}
			if (this.customControllerLayouts == null)
			{
				return -1;
			}
			for (int i = 0; i < this.customControllerLayouts.Count; i++)
			{
				if (this.customControllerLayouts[i].name.Equals(name, 5))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x00084220 File Offset: 0x00082420
		public string GetCustomControllerLayoutNameById(int id)
		{
			if (this.customControllerLayouts != null)
			{
				for (int i = 0; i < this.customControllerLayouts.Count; i++)
				{
					if (this.customControllerLayouts[i].id == id)
					{
						return this.customControllerLayouts[i].name;
					}
				}
			}
			return "Unknown";
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x00024A56 File Offset: 0x00022C56
		public string GetLayoutNameById(ControllerType controllerType, int id)
		{
			switch (controllerType)
			{
			case ControllerType.Keyboard:
				return this.GetKeyboardLayoutNameById(id);
			case ControllerType.Mouse:
				return this.GetMouseLayoutNameById(id);
			case ControllerType.Joystick:
				return this.GetJoystickLayoutNameById(id);
			default:
				if (controllerType != ControllerType.Custom)
				{
					throw new NotImplementedException();
				}
				return this.GetCustomControllerLayoutNameById(id);
			}
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x00084278 File Offset: 0x00082478
		internal ControllerMap mbzNTwPlQcKieAgeJIFSkUsibWYN(Controller A_1, int A_2, int A_3)
		{
			if (A_1 == null)
			{
				return null;
			}
			ControllerType type = A_1.type;
			switch (type)
			{
			case ControllerType.Keyboard:
				return this.FindKeyboardMap_Game((Keyboard)A_1, A_2, A_3);
			case ControllerType.Mouse:
				return this.FindMouseMap_Game((Mouse)A_1, A_2, A_3);
			case ControllerType.Joystick:
				return this.DWgCOzBQBzeLHMmVfwBsMttEbaMxA((Joystick)A_1, A_2, A_3);
			default:
				if (type != ControllerType.Custom)
				{
					throw new NotImplementedException();
				}
				return this.ubxmKdiOUkXnlyUGWFbQLBLiDeVEA(A_2, ((CustomController)A_1).sourceControllerId, A_3);
			}
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x000842F0 File Offset: 0x000824F0
		public ControllerMap_Editor GetJoystickMap(int categoryId, Guid hardwareGuid, int layoutId)
		{
			if (this.joystickMaps == null)
			{
				return null;
			}
			for (int i = 0; i < this.joystickMaps.Count; i++)
			{
				if (this.joystickMaps[i].categoryId == categoryId && this.joystickMaps[i].layoutId == layoutId && StringTools.ToGuid(this.joystickMaps[i].hardwareGuidString) == hardwareGuid)
				{
					return this.joystickMaps[i];
				}
			}
			return null;
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x00084374 File Offset: 0x00082574
		public ControllerMap_Editor GetJoystickMapById(int id, out int joystickMapIndex)
		{
			joystickMapIndex = -1;
			if (this.joystickMaps == null)
			{
				return null;
			}
			for (int i = 0; i < this.joystickMaps.Count; i++)
			{
				if (this.joystickMaps[i].id == id)
				{
					joystickMapIndex = i;
					return this.joystickMaps[i];
				}
			}
			return null;
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x000843CC File Offset: 0x000825CC
		public List<ControllerMap_Editor> GetJoystickMaps(Guid hardwareGuid)
		{
			if (this.joystickMaps == null)
			{
				return null;
			}
			List<ControllerMap_Editor> list = new List<ControllerMap_Editor>();
			for (int i = 0; i < this.joystickMaps.Count; i++)
			{
				if (StringTools.ToGuid(this.joystickMaps[i].hardwareGuidString) == hardwareGuid)
				{
					list.Add(this.joystickMaps[i]);
				}
			}
			return list;
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x00084430 File Offset: 0x00082630
		public int GetJoystickMapId(int categoryId, Guid hardwareGuid, int layoutId)
		{
			if (this.joystickMaps == null)
			{
				return -1;
			}
			for (int i = 0; i < this.joystickMaps.Count; i++)
			{
				if (this.joystickMaps[i].categoryId == categoryId && this.joystickMaps[i].layoutId == layoutId && StringTools.ToGuid(this.joystickMaps[i].hardwareGuidString) == hardwareGuid)
				{
					return this.joystickMaps[i].id;
				}
			}
			return -1;
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x000844B8 File Offset: 0x000826B8
		public bool HasJoystickMap(int categoryId, Guid hardwareGuid, int layoutId)
		{
			if (this.joystickMaps == null)
			{
				return false;
			}
			for (int i = 0; i < this.joystickMaps.Count; i++)
			{
				if (this.joystickMaps[i].categoryId == categoryId && this.joystickMaps[i].layoutId == layoutId && StringTools.ToGuid(this.joystickMaps[i].hardwareGuidString) == hardwareGuid)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x00084530 File Offset: 0x00082730
		public bool HasJoystickMap(Guid hardwareGuid)
		{
			if (this.joystickMaps == null)
			{
				return false;
			}
			for (int i = 0; i < this.joystickMaps.Count; i++)
			{
				if (StringTools.ToGuid(this.joystickMaps[i].hardwareGuidString) == hardwareGuid)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x00084580 File Offset: 0x00082780
		public bool HasJoystickMapInCategory(Guid hardwareGuid, int categoryId)
		{
			if (this.joystickMaps == null)
			{
				return false;
			}
			for (int i = 0; i < this.joystickMaps.Count; i++)
			{
				if (StringTools.ToGuid(this.joystickMaps[i].hardwareGuidString) == hardwareGuid && this.joystickMaps[i].categoryId == categoryId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x000845E4 File Offset: 0x000827E4
		public bool CreateJoystickMap(int categoryId, Guid joystickOrTemplateGuid, int layoutId)
		{
			if (this.joystickMaps == null)
			{
				this.joystickMaps = new List<ControllerMap_Editor>();
			}
			ControllerMap_Editor controllerMap_Editor = new ControllerMap_Editor();
			controllerMap_Editor.id = this.GetNewJoystickMapId();
			controllerMap_Editor.categoryId = categoryId;
			controllerMap_Editor.layoutId = layoutId;
			controllerMap_Editor.hardwareGuidString = joystickOrTemplateGuid.ToString();
			this.joystickMaps.Add(controllerMap_Editor);
			return false;
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x00084644 File Offset: 0x00082844
		public void DeleteJoystickMap(int id)
		{
			if (this.joystickMaps == null)
			{
				return;
			}
			for (int i = this.joystickMaps.Count - 1; i >= 0; i--)
			{
				if (this.joystickMaps[i].id == id)
				{
					this.joystickMaps.RemoveAt(i);
				}
			}
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x00084694 File Offset: 0x00082894
		public int DuplicateJoystickMap(int index)
		{
			if (this.joystickMaps == null || index < 0 || index >= this.joystickMaps.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			ControllerMap_Editor controllerMap_Editor = this.joystickMaps[index].Clone();
			controllerMap_Editor.id = this.GetNewJoystickMapId();
			this.joystickMaps.Add(controllerMap_Editor);
			return this.joystickMaps.Count - 1;
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x00024A96 File Offset: 0x00022C96
		internal JoystickMap keAmmcDenhmBUFsTYhLkOFtflMvy(HardwareControllerMapIdentifier A_1, int A_2, int A_3)
		{
			return this.DWgCOzBQBzeLHMmVfwBsMttEbaMxA(new HardwareControllerMapIdentifier(A_1.guid, A_1.inputSource, A_1.actualInputPlatform, A_1.variantIndex), A_2, A_3);
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x00024ABD File Offset: 0x00022CBD
		internal JoystickMap DWgCOzBQBzeLHMmVfwBsMttEbaMxA(Joystick A_1, int A_2, int A_3)
		{
			if (A_1 == null)
			{
				return null;
			}
			return this.DWgCOzBQBzeLHMmVfwBsMttEbaMxA(A_1.EMeHlvgzaiFzKPqdnRBEKJUyCKdIA, A_2, A_3);
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x00084700 File Offset: 0x00082900
		private JoystickMap DWgCOzBQBzeLHMmVfwBsMttEbaMxA(HardwareControllerMapIdentifier A_1, int A_2, int A_3)
		{
			Guid guid = A_1.guid;
			HardwareJoystickMap hardwareJoystickMap = ReInput.iqAjrZUTucGnWXWaWNFiNtDZYjig(guid);
			ControllerMap_Editor controllerMap_Editor = this.JTMRXueDMGiPfbuZbWoeiVjXDjZt(A_2, guid, A_3, false);
			if (controllerMap_Editor != null)
			{
				JoystickMap joystickMap = controllerMap_Editor.lbWJihIUTUnACWmgrOmTlfRlIDIt(this.containsActionDelegate, A_1, hardwareJoystickMap, controllerMap_Editor.hardwareGuid == ReInput.defaultHardwareJoystickMapGuid);
				joystickMap.XFEgceEQAbHhgLFwgObDffOtswQlA(guid, A_2, A_3);
				return joystickMap;
			}
			if (hardwareJoystickMap != null)
			{
				foreach (Guid guid2 in hardwareJoystickMap.TemplateGuids)
				{
					if (!(guid2 == Guid.Empty))
					{
						HardwareJoystickTemplateMap hardwareJoystickTemplateMap = ReInput.muWCAADyPffHUIngHEVmmivkDQNbb(guid2);
						if (hardwareJoystickTemplateMap != null)
						{
							controllerMap_Editor = this.JTMRXueDMGiPfbuZbWoeiVjXDjZt(A_2, guid2, A_3, false);
							if (controllerMap_Editor != null)
							{
								JoystickMap joystickMap = this.DzSxAzfUNMNAGCDCYQnOFkOPmKoR(A_1, controllerMap_Editor, hardwareJoystickTemplateMap, hardwareJoystickMap, A_2, A_3);
								if (joystickMap != null)
								{
									joystickMap.XFEgceEQAbHhgLFwgObDffOtswQlA(guid, A_2, A_3);
									return joystickMap;
								}
							}
						}
					}
				}
			}
			if (guid == Guid.Empty)
			{
				controllerMap_Editor = this.JTMRXueDMGiPfbuZbWoeiVjXDjZt(A_2, Guid.Empty, A_3, false);
				if (controllerMap_Editor != null)
				{
					JoystickMap joystickMap = controllerMap_Editor.lbWJihIUTUnACWmgrOmTlfRlIDIt(this.containsActionDelegate, A_1, null, controllerMap_Editor.hardwareGuid == ReInput.defaultHardwareJoystickMapGuid);
					joystickMap.XFEgceEQAbHhgLFwgObDffOtswQlA(guid, A_2, A_3);
					if (joystickMap != null)
					{
						return joystickMap;
					}
				}
			}
			return JoystickMap.GGaBEpxRLkDxLMAeKAjsDZppqrtOA(guid, A_2, A_3);
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x0008484C File Offset: 0x00082A4C
		private ControllerMap_Editor JTMRXueDMGiPfbuZbWoeiVjXDjZt(int A_1, Guid A_2, int A_3, bool A_4)
		{
			ControllerMap_Editor controllerMap_Editor = this.GetJoystickMap(A_1, A_2, A_3);
			if (controllerMap_Editor != null)
			{
				return controllerMap_Editor;
			}
			if (A_4)
			{
				controllerMap_Editor = this.UacCneYIqreuyXmpFHietTRCcNDu(A_1, A_2, A_3);
				if (controllerMap_Editor != null)
				{
					return controllerMap_Editor;
				}
			}
			return null;
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x0008487C File Offset: 0x00082A7C
		private ControllerMap_Editor UacCneYIqreuyXmpFHietTRCcNDu(int A_1, Guid A_2, int A_3)
		{
			List<ControllerMap_Editor> list = this.GetJoystickMaps(A_2);
			if (list != null && list.Count > 0)
			{
				this.MkEmQmXTelXhuEOEJqQkckJeHjDm(list, this.joystickLayouts);
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].categoryId == A_1)
					{
						return list[i];
					}
				}
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j].categoryId == 0)
					{
						return list[j];
					}
				}
			}
			return null;
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x000848FC File Offset: 0x00082AFC
		private JoystickMap DzSxAzfUNMNAGCDCYQnOFkOPmKoR(HardwareControllerMapIdentifier A_1, ControllerMap_Editor A_2, HardwareJoystickTemplateMap A_3, HardwareJoystickMap A_4, int A_5, int A_6)
		{
			if (A_3 == null)
			{
				return null;
			}
			ControllerMap_Editor controllerMap_Editor = A_2.Clone();
			string text;
			if (!A_3.EbYXbMGkLCuyKItzBJdMhrCGvcbr(controllerMap_Editor, A_4, A_1.guid, out text))
			{
				Logger.LogError(string.Concat(new string[]
				{
					"Error remapping joystick template ",
					A_3.Guid.ToString(),
					" to joystick ",
					A_1.guid.ToString(),
					"\nReason: ",
					text
				}));
				return null;
			}
			return controllerMap_Editor.lbWJihIUTUnACWmgrOmTlfRlIDIt(this.containsActionDelegate, A_1, A_4, controllerMap_Editor.hardwareGuid == ReInput.defaultHardwareJoystickMapGuid);
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x000849AC File Offset: 0x00082BAC
		private JoystickMap cbnmMnGjEGIviowXTtzVcWhFyCUk(JoystickMap A_1, HardwareControllerMapIdentifier A_2)
		{
			if (A_1 == null)
			{
				return null;
			}
			HardwareJoystickMap hardwareJoystickMap = ReInput.iqAjrZUTucGnWXWaWNFiNtDZYjig(A_1.hardwareGuid);
			if (hardwareJoystickMap == null)
			{
				return null;
			}
			HardwareJoystickMap hardwareJoystickMap2 = ReInput.iqAjrZUTucGnWXWaWNFiNtDZYjig(Guid.Empty);
			if (hardwareJoystickMap2 == null)
			{
				return null;
			}
			int[] array;
			int[] array2;
			hardwareJoystickMap.GetElementIdentifiersForControllerElements(A_2, false, out array, out array2);
			if (array == null && array2 == null)
			{
				return null;
			}
			bool flag = false;
			List<int> list = new List<int>();
			foreach (ActionElementMap actionElementMap in A_1.AllMaps)
			{
				ControllerElementIdentifier elementIdentifier = hardwareJoystickMap2.GetElementIdentifier(actionElementMap._elementIdentifierId);
				if (elementIdentifier != null)
				{
					string name = elementIdentifier.name;
					if (!string.IsNullOrEmpty(name))
					{
						int num = 0;
						int num2 = name.IndexOf("button", 0, 5);
						if (num2 < 0)
						{
							num2 = name.IndexOf("axis", 0, 5);
							num = 1;
						}
						if (num2 >= 0 && (num != 0 || array != null) && (num != 1 || array2 != null))
						{
							string text = Regex.Replace(name, "[^0-9]+", "");
							Logger.Log(text);
							int num3;
							if (int.TryParse(text, ref num3))
							{
								if (num == 0)
								{
									if (num3 >= array.Length)
									{
										goto IL_0124;
									}
									actionElementMap._elementIdentifierId = array[num3];
								}
								else
								{
									if (num3 >= array2.Length)
									{
										goto IL_0124;
									}
									actionElementMap._elementIdentifierId = array2[num3];
								}
								flag = true;
								continue;
							}
						}
					}
				}
				IL_0124:
				list.Add(actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc);
			}
			for (int i = 0; i < list.Count; i++)
			{
				A_1.DeleteElementMap(list[i]);
			}
			if (!flag)
			{
				return null;
			}
			return A_1;
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x00084B44 File Offset: 0x00082D44
		public ControllerMap_Editor GetKeyboardMap(int categoryId, int layoutId)
		{
			if (this.keyboardMaps == null)
			{
				return null;
			}
			for (int i = 0; i < this.keyboardMaps.Count; i++)
			{
				if (this.keyboardMaps[i].categoryId == categoryId && this.keyboardMaps[i].layoutId == layoutId)
				{
					return this.keyboardMaps[i];
				}
			}
			return null;
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x00084BA8 File Offset: 0x00082DA8
		public int GetKeyboardMapId(int categoryId, int layoutId)
		{
			if (this.keyboardMaps == null)
			{
				return -1;
			}
			for (int i = 0; i < this.keyboardMaps.Count; i++)
			{
				if (this.keyboardMaps[i].categoryId == categoryId && this.keyboardMaps[i].layoutId == layoutId)
				{
					return this.keyboardMaps[i].id;
				}
			}
			return -1;
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x00084C10 File Offset: 0x00082E10
		public bool HasKeyboardMap(int categoryId, Guid hardwareGuid, int layoutId)
		{
			if (this.keyboardMaps == null)
			{
				return false;
			}
			for (int i = 0; i < this.keyboardMaps.Count; i++)
			{
				if (this.keyboardMaps[i].categoryId == categoryId && this.keyboardMaps[i].layoutId == layoutId && StringTools.ToGuid(this.keyboardMaps[i].hardwareGuidString) == hardwareGuid)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x00084C88 File Offset: 0x00082E88
		public bool CreateKeyboardMap(int categoryId, int layoutId)
		{
			if (this.keyboardMaps == null)
			{
				this.keyboardMaps = new List<ControllerMap_Editor>();
			}
			ControllerMap_Editor controllerMap_Editor = new ControllerMap_Editor();
			controllerMap_Editor.id = this.GetNewKeyboardMapId();
			controllerMap_Editor.categoryId = categoryId;
			controllerMap_Editor.layoutId = layoutId;
			this.keyboardMaps.Add(controllerMap_Editor);
			return false;
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x00084CD8 File Offset: 0x00082ED8
		public void DeleteKeyboardMap(int id)
		{
			if (this.keyboardMaps == null)
			{
				return;
			}
			for (int i = this.keyboardMaps.Count - 1; i >= 0; i--)
			{
				if (this.keyboardMaps[i].id == id)
				{
					this.keyboardMaps.RemoveAt(i);
				}
			}
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x00084D28 File Offset: 0x00082F28
		public int DuplicateKeyboardMap(int index)
		{
			if (this.keyboardMaps == null || index < 0 || index >= this.keyboardMaps.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			ControllerMap_Editor controllerMap_Editor = this.keyboardMaps[index].Clone();
			controllerMap_Editor.id = this.GetNewKeyboardMapId();
			this.keyboardMaps.Add(controllerMap_Editor);
			return this.keyboardMaps.Count - 1;
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x00084D94 File Offset: 0x00082F94
		public ControllerMap_Editor GetKeyboardMapById(int id, out int keyboardMapIndex)
		{
			keyboardMapIndex = -1;
			if (this.keyboardMaps == null)
			{
				return null;
			}
			for (int i = 0; i < this.keyboardMaps.Count; i++)
			{
				if (this.keyboardMaps[i].id == id)
				{
					keyboardMapIndex = i;
					return this.keyboardMaps[i];
				}
			}
			return null;
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x00084DEC File Offset: 0x00082FEC
		public KeyboardMap FindKeyboardMap_Game(Keyboard keyboard, int categoryId, int layoutId)
		{
			ControllerMap_Editor controllerMap_Editor = this.gtaIKPDmVlAIxhIhXOGiquVmcQaA(this.keyboardMaps, this.keyboardLayouts, categoryId, layoutId, false);
			KeyboardMap keyboardMap;
			if (controllerMap_Editor != null)
			{
				keyboardMap = controllerMap_Editor.cgcgjyWqYCjljBOpGyVlDKJxxZTk(this.containsActionDelegate);
				keyboardMap.XFEgceEQAbHhgLFwgObDffOtswQlA(keyboard.uWTHzqvHitNGSXrSNRJmKzfnpnfX, categoryId, layoutId);
			}
			else
			{
				keyboardMap = KeyboardMap.GGaBEpxRLkDxLMAeKAjsDZppqrtOA(keyboard.uWTHzqvHitNGSXrSNRJmKzfnpnfX, categoryId, layoutId);
			}
			return keyboardMap;
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x00084E40 File Offset: 0x00083040
		public bool HasKeyboardMapInCategory(int categoryId)
		{
			if (this.keyboardMaps == null)
			{
				return false;
			}
			for (int i = 0; i < this.keyboardMaps.Count; i++)
			{
				if (this.keyboardMaps[i].categoryId == categoryId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x00084E84 File Offset: 0x00083084
		public bool HasKeyboardMapInLayout(int categoryId, int layoutId)
		{
			if (this.keyboardMaps == null)
			{
				return false;
			}
			for (int i = 0; i < this.keyboardMaps.Count; i++)
			{
				if (this.keyboardMaps[i].categoryId == categoryId && this.keyboardMaps[i].layoutId == layoutId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x00084EDC File Offset: 0x000830DC
		public ControllerMap_Editor GetMouseMap(int categoryId, int layoutId)
		{
			if (this.mouseMaps == null)
			{
				return null;
			}
			for (int i = 0; i < this.mouseMaps.Count; i++)
			{
				if (this.mouseMaps[i].categoryId == categoryId && this.mouseMaps[i].layoutId == layoutId)
				{
					return this.mouseMaps[i];
				}
			}
			return null;
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x00084F40 File Offset: 0x00083140
		public int GetMouseMapId(int categoryId, int layoutId)
		{
			if (this.mouseMaps == null)
			{
				return -1;
			}
			for (int i = 0; i < this.mouseMaps.Count; i++)
			{
				if (this.mouseMaps[i].categoryId == categoryId && this.mouseMaps[i].layoutId == layoutId)
				{
					return this.mouseMaps[i].id;
				}
			}
			return -1;
		}

		// Token: 0x06001C16 RID: 7190 RVA: 0x00084FA8 File Offset: 0x000831A8
		public bool HasMouseMap(int categoryId, Guid hardwareGuid, int layoutId)
		{
			if (this.mouseMaps == null)
			{
				return false;
			}
			for (int i = 0; i < this.mouseMaps.Count; i++)
			{
				if (this.mouseMaps[i].categoryId == categoryId && this.mouseMaps[i].layoutId == layoutId && StringTools.ToGuid(this.mouseMaps[i].hardwareGuidString) == hardwareGuid)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x00085020 File Offset: 0x00083220
		public bool CreateMouseMap(int categoryId, int layoutId)
		{
			if (this.mouseMaps == null)
			{
				this.mouseMaps = new List<ControllerMap_Editor>();
			}
			ControllerMap_Editor controllerMap_Editor = new ControllerMap_Editor();
			controllerMap_Editor.id = this.GetNewMouseMapId();
			controllerMap_Editor.categoryId = categoryId;
			controllerMap_Editor.layoutId = layoutId;
			this.mouseMaps.Add(controllerMap_Editor);
			return false;
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x00085070 File Offset: 0x00083270
		public void DeleteMouseMap(int id)
		{
			if (this.mouseMaps == null)
			{
				return;
			}
			for (int i = this.mouseMaps.Count - 1; i >= 0; i--)
			{
				if (this.mouseMaps[i].id == id)
				{
					this.mouseMaps.RemoveAt(i);
				}
			}
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x000850C0 File Offset: 0x000832C0
		public int DuplicateMouseMap(int index)
		{
			if (this.mouseMaps == null || index < 0 || index >= this.mouseMaps.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			ControllerMap_Editor controllerMap_Editor = this.mouseMaps[index].Clone();
			controllerMap_Editor.id = this.GetNewMouseMapId();
			this.mouseMaps.Add(controllerMap_Editor);
			return this.mouseMaps.Count - 1;
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x0008512C File Offset: 0x0008332C
		public ControllerMap_Editor GetMouseMapById(int id, out int mouseMapIndex)
		{
			mouseMapIndex = -1;
			if (this.mouseMaps == null)
			{
				return null;
			}
			for (int i = 0; i < this.mouseMaps.Count; i++)
			{
				if (this.mouseMaps[i].id == id)
				{
					mouseMapIndex = i;
					return this.mouseMaps[i];
				}
			}
			return null;
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x00085184 File Offset: 0x00083384
		public MouseMap FindMouseMap_Game(Mouse mouse, int categoryId, int layoutId)
		{
			ControllerMap_Editor controllerMap_Editor = this.gtaIKPDmVlAIxhIhXOGiquVmcQaA(this.mouseMaps, this.mouseLayouts, categoryId, layoutId, false);
			MouseMap mouseMap;
			if (controllerMap_Editor != null)
			{
				mouseMap = controllerMap_Editor.brwFZaHhKOvPkzrqGSDcERRsejLcA(this.containsActionDelegate);
				mouseMap.XFEgceEQAbHhgLFwgObDffOtswQlA(mouse.uWTHzqvHitNGSXrSNRJmKzfnpnfX, categoryId, layoutId);
			}
			else
			{
				mouseMap = MouseMap.GGaBEpxRLkDxLMAeKAjsDZppqrtOA(mouse.uWTHzqvHitNGSXrSNRJmKzfnpnfX, categoryId, layoutId);
			}
			return mouseMap;
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x000851D8 File Offset: 0x000833D8
		public bool HasMouseMapInCategory(int categoryId)
		{
			if (this.mouseMaps == null)
			{
				return false;
			}
			for (int i = 0; i < this.mouseMaps.Count; i++)
			{
				if (this.mouseMaps[i].categoryId == categoryId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x0008521C File Offset: 0x0008341C
		public bool HasMouseMapInLayout(int categoryId, int layoutId)
		{
			if (this.mouseMaps == null)
			{
				return false;
			}
			for (int i = 0; i < this.mouseMaps.Count; i++)
			{
				if (this.mouseMaps[i].categoryId == categoryId && this.mouseMaps[i].layoutId == layoutId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x00085274 File Offset: 0x00083474
		public ControllerMap_Editor GetCustomControllerMap(int categoryId, int controllerUid, int layoutId)
		{
			if (this.customControllerMaps == null)
			{
				return null;
			}
			for (int i = 0; i < this.customControllerMaps.Count; i++)
			{
				if (this.customControllerMaps[i].categoryId == categoryId && this.customControllerMaps[i].layoutId == layoutId && this.customControllerMaps[i].customControllerUid == controllerUid)
				{
					return this.customControllerMaps[i];
				}
			}
			return null;
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x000852EC File Offset: 0x000834EC
		public ControllerMap_Editor GetCustomControllerMapById(int mapId, out int customControllerMapIndex)
		{
			customControllerMapIndex = -1;
			if (this.customControllerMaps == null)
			{
				return null;
			}
			for (int i = 0; i < this.customControllerMaps.Count; i++)
			{
				if (this.customControllerMaps[i].id == mapId)
				{
					customControllerMapIndex = i;
					return this.customControllerMaps[i];
				}
			}
			return null;
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x00085344 File Offset: 0x00083544
		public List<ControllerMap_Editor> GetCustomControllerMaps(int controllerUid)
		{
			if (this.customControllerMaps == null)
			{
				return null;
			}
			List<ControllerMap_Editor> list = new List<ControllerMap_Editor>();
			for (int i = 0; i < this.customControllerMaps.Count; i++)
			{
				if (this.customControllerMaps[i].customControllerUid == controllerUid)
				{
					list.Add(this.customControllerMaps[i]);
				}
			}
			return list;
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x000853A0 File Offset: 0x000835A0
		public int GetCustomControllerMapId(int categoryId, int controllerUid, int layoutId)
		{
			if (this.customControllerMaps == null)
			{
				return -1;
			}
			for (int i = 0; i < this.customControllerMaps.Count; i++)
			{
				if (this.customControllerMaps[i].categoryId == categoryId && this.customControllerMaps[i].layoutId == layoutId && this.customControllerMaps[i].customControllerUid == controllerUid)
				{
					return this.customControllerMaps[i].id;
				}
			}
			return -1;
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x0008541C File Offset: 0x0008361C
		public bool HasCustomControllerMap(int mapId, int categoryId, int layoutId)
		{
			if (this.customControllerMaps == null)
			{
				return false;
			}
			for (int i = 0; i < this.customControllerMaps.Count; i++)
			{
				if (this.customControllerMaps[i].categoryId == categoryId && this.customControllerMaps[i].layoutId == layoutId && this.customControllerMaps[i].id == mapId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x00085488 File Offset: 0x00083688
		public bool HasCustomControllerMap(int mapId)
		{
			if (this.customControllerMaps == null)
			{
				return false;
			}
			for (int i = 0; i < this.customControllerMaps.Count; i++)
			{
				if (this.customControllerMaps[i].id == mapId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x000854CC File Offset: 0x000836CC
		public bool HasCustomControllerMapInCategory(int controllerUid, int categoryId)
		{
			if (this.customControllerMaps == null)
			{
				return false;
			}
			for (int i = 0; i < this.customControllerMaps.Count; i++)
			{
				if (this.customControllerMaps[i].customControllerUid == controllerUid && this.customControllerMaps[i].categoryId == categoryId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x00085524 File Offset: 0x00083724
		public bool CreateCustomControllerMap(int categoryId, int controllerUid, int layoutId)
		{
			if (this.customControllerMaps == null)
			{
				this.customControllerMaps = new List<ControllerMap_Editor>();
			}
			ControllerMap_Editor controllerMap_Editor = new ControllerMap_Editor();
			controllerMap_Editor.id = this.GetNewCustomControllerMapId();
			controllerMap_Editor.categoryId = categoryId;
			controllerMap_Editor.layoutId = layoutId;
			controllerMap_Editor.hardwareGuidString = string.Empty;
			controllerMap_Editor.customControllerUid = controllerUid;
			this.customControllerMaps.Add(controllerMap_Editor);
			return false;
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x00085584 File Offset: 0x00083784
		public void DeleteCustomControllerMap(int mapId)
		{
			if (this.customControllerMaps == null)
			{
				return;
			}
			for (int i = this.customControllerMaps.Count - 1; i >= 0; i--)
			{
				if (this.customControllerMaps[i].id == mapId)
				{
					this.customControllerMaps.RemoveAt(i);
				}
			}
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x000855D4 File Offset: 0x000837D4
		public int DuplicateCustomControllerMap(int index)
		{
			if (this.customControllerMaps == null || index < 0 || index >= this.customControllerMaps.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			ControllerMap_Editor controllerMap_Editor = this.customControllerMaps[index].Clone();
			controllerMap_Editor.id = this.GetNewCustomControllerMapId();
			this.customControllerMaps.Add(controllerMap_Editor);
			return this.customControllerMaps.Count - 1;
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x00024AD2 File Offset: 0x00022CD2
		internal CustomControllerMap ubxmKdiOUkXnlyUGWFbQLBLiDeVEA(Guid A_1, int A_2, int A_3)
		{
			return this.ubxmKdiOUkXnlyUGWFbQLBLiDeVEA(this.GetCustomControllerByHardwareTypeGuid(A_1), A_2, A_3);
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x00024AE3 File Offset: 0x00022CE3
		internal CustomControllerMap ubxmKdiOUkXnlyUGWFbQLBLiDeVEA(int A_1, int A_2, int A_3)
		{
			return this.ubxmKdiOUkXnlyUGWFbQLBLiDeVEA(this.GetCustomControllerById(A_2), A_1, A_3);
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x00085640 File Offset: 0x00083840
		private CustomControllerMap ubxmKdiOUkXnlyUGWFbQLBLiDeVEA(CustomController_Editor A_1, int A_2, int A_3)
		{
			if (A_1 == null)
			{
				return null;
			}
			int id = A_1.id;
			ControllerMap_Editor controllerMap_Editor = this.CraQbiEnbmfwghnQntHrfakEOdAe(A_2, id, A_3, false);
			if (controllerMap_Editor != null)
			{
				CustomControllerMap customControllerMap = controllerMap_Editor.BujNBceDiQesjAqJFbgEKHRjiOKcb(new Func<int, bool>(this.ContainsAction), A_1);
				customControllerMap.XFEgceEQAbHhgLFwgObDffOtswQlA(A_1.typeGuid, id, A_2, A_3);
				return customControllerMap;
			}
			CustomControllerMap customControllerMap2 = CustomControllerMap.GGaBEpxRLkDxLMAeKAjsDZppqrtOA(A_1.typeGuid, id, A_2, A_3);
			customControllerMap2.XFEgceEQAbHhgLFwgObDffOtswQlA(A_1.typeGuid, id, A_2, A_3);
			return customControllerMap2;
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x000856A8 File Offset: 0x000838A8
		private ControllerMap_Editor CraQbiEnbmfwghnQntHrfakEOdAe(int A_1, int A_2, int A_3, bool A_4)
		{
			ControllerMap_Editor controllerMap_Editor = this.GetCustomControllerMap(A_1, A_2, A_3);
			if (controllerMap_Editor != null)
			{
				return controllerMap_Editor;
			}
			if (A_4)
			{
				controllerMap_Editor = this.irLvekjCeFfdItmTvztbtDdzhkLi(A_1, A_2, A_3);
				if (controllerMap_Editor != null)
				{
					return controllerMap_Editor;
				}
			}
			return null;
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x000856D8 File Offset: 0x000838D8
		private ControllerMap_Editor irLvekjCeFfdItmTvztbtDdzhkLi(int A_1, int A_2, int A_3)
		{
			List<ControllerMap_Editor> list = this.GetCustomControllerMaps(A_2);
			if (list != null && list.Count > 0)
			{
				this.MkEmQmXTelXhuEOEJqQkckJeHjDm(list, this.customControllerLayouts);
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].categoryId == A_1)
					{
						return list[i];
					}
				}
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j].categoryId == 0)
					{
						return list[j];
					}
				}
			}
			return null;
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x00024AF4 File Offset: 0x00022CF4
		public void DeleteControllerMap(ControllerType controllerType, int id)
		{
			switch (controllerType)
			{
			case ControllerType.Keyboard:
				this.DeleteKeyboardMap(id);
				return;
			case ControllerType.Mouse:
				this.DeleteMouseMap(id);
				return;
			case ControllerType.Joystick:
				this.DeleteJoystickMap(id);
				return;
			default:
				if (controllerType != ControllerType.Custom)
				{
					throw new NotImplementedException();
				}
				this.DeleteCustomControllerMap(id);
				return;
			}
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x00085758 File Offset: 0x00083958
		public ControllerMap_Editor GetControllerMapByIndex(ControllerType controllerType, int index)
		{
			switch (controllerType)
			{
			case ControllerType.Keyboard:
				if (this.keyboardMaps == null)
				{
					return null;
				}
				return this.keyboardMaps[index];
			case ControllerType.Mouse:
				if (this.mouseMaps == null)
				{
					return null;
				}
				return this.mouseMaps[index];
			case ControllerType.Joystick:
				if (this.joystickMaps == null)
				{
					return null;
				}
				return this.joystickMaps[index];
			default:
				if (controllerType != ControllerType.Custom)
				{
					throw new NotImplementedException();
				}
				if (this.customControllerMaps == null)
				{
					return null;
				}
				return this.customControllerMaps[index];
			}
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x000857E0 File Offset: 0x000839E0
		public ControllerMap_Editor GetControllerMapById(ControllerType controllerType, int id, out int controllerMapIndex)
		{
			switch (controllerType)
			{
			case ControllerType.Keyboard:
				return this.GetKeyboardMapById(id, out controllerMapIndex);
			case ControllerType.Mouse:
				return this.GetMouseMapById(id, out controllerMapIndex);
			case ControllerType.Joystick:
				return this.GetJoystickMapById(id, out controllerMapIndex);
			default:
				if (controllerType != ControllerType.Custom)
				{
					throw new NotImplementedException();
				}
				return this.GetCustomControllerMapById(id, out controllerMapIndex);
			}
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x00024B34 File Offset: 0x00022D34
		public int DuplicateControllerMap(ControllerType controllerType, int index)
		{
			switch (controllerType)
			{
			case ControllerType.Keyboard:
				return this.DuplicateKeyboardMap(index);
			case ControllerType.Mouse:
				return this.DuplicateMouseMap(index);
			case ControllerType.Joystick:
				return this.DuplicateJoystickMap(index);
			default:
				if (controllerType != ControllerType.Custom)
				{
					throw new NotImplementedException();
				}
				return this.DuplicateCustomControllerMap(index);
			}
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x00085830 File Offset: 0x00083A30
		internal ControllerTemplateMap WXPkQEOOBRjtLpLomLhSsQKEWXkg(Guid A_1, int A_2, int A_3)
		{
			ControllerMap_Editor joystickMap = this.GetJoystickMap(A_2, A_1, A_3);
			if (joystickMap == null)
			{
				return null;
			}
			return joystickMap.oxEktxtkEEEQGuvHEjCsPqLcBfuO();
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x00024B74 File Offset: 0x00022D74
		public void AddCustomController()
		{
			if (this.customControllers == null)
			{
				this.customControllers = new List<CustomController_Editor>();
			}
			this.customControllers.Add(this.JiTeZRJveFwLDjLbSeiANpwEfKDT());
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x00085854 File Offset: 0x00083A54
		public void InsertCustomController(int index)
		{
			if (this.customControllers == null)
			{
				this.customControllers = new List<CustomController_Editor>();
			}
			if (index < 0 || index >= this.customControllers.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.customControllers.Insert(index, this.JiTeZRJveFwLDjLbSeiANpwEfKDT());
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x000858A4 File Offset: 0x00083AA4
		public void DeleteCustomController(int index)
		{
			if (this.customControllers == null || index < 0 || index >= this.customControllers.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int id = this.customControllers[index].id;
			if (this.customControllerMaps != null)
			{
				for (int i = this.customControllerMaps.Count - 1; i >= 0; i--)
				{
					if (this.customControllerMaps[i].customControllerUid == id)
					{
						this.customControllerMaps.RemoveAt(i);
					}
				}
			}
			this.customControllers.RemoveAt(index);
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x00024B9A File Offset: 0x00022D9A
		public bool ReorderCustomController(int index, bool offsetDown, bool offsetNow)
		{
			return ListTools.OffsetAtIndex<CustomController_Editor>(this.customControllers, index, offsetDown, offsetNow);
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x00085934 File Offset: 0x00083B34
		public void DuplicateCustomController(int index, bool duplicateMaps)
		{
			if (this.customControllers == null || index < 0 || index >= this.customControllers.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			CustomController_Editor customController_Editor = this.customControllers[index].Clone();
			customController_Editor.id = this.GetNewCustomControllerId();
			customController_Editor.typeGuid = Guid.NewGuid();
			customController_Editor.name = StringTools.IterateName(customController_Editor.name, -1, this.GetCustomControllerNames());
			if (index == this.customControllers.Count - 1)
			{
				this.customControllers.Add(customController_Editor);
			}
			else
			{
				this.customControllers.Insert(index + 1, customController_Editor);
			}
			if (duplicateMaps)
			{
				int id = customController_Editor.id;
				int id2 = this.customControllers[index].id;
				if (this.customControllerMaps != null)
				{
					for (int i = this.customControllerMaps.Count - 1; i >= 0; i--)
					{
						if (this.customControllerMaps[i].customControllerUid == id2)
						{
							int num = this.DuplicateCustomControllerMap(i);
							if (num >= 0)
							{
								this.customControllerMaps[num].customControllerUid = id;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x00085A48 File Offset: 0x00083C48
		public int GetCustomControllerMapCount(int controllerUid)
		{
			if (this.customControllers == null)
			{
				return 0;
			}
			int num = 0;
			if (this.customControllerMaps != null)
			{
				for (int i = 0; i < this.customControllerMaps.Count; i++)
				{
					if (this.customControllerMaps[i].customControllerUid == controllerUid)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x00085A98 File Offset: 0x00083C98
		public int GetCustomControllerIndex(int id)
		{
			if (this.customControllers == null)
			{
				return 0;
			}
			for (int i = 0; i < this.customControllers.Count; i++)
			{
				if (this.customControllers[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x00085ADC File Offset: 0x00083CDC
		public string[] GetCustomControllerNames()
		{
			if (this.customControllers == null)
			{
				return null;
			}
			string[] array = new string[this.customControllers.Count];
			for (int i = 0; i < this.customControllers.Count; i++)
			{
				array[i] = this.customControllers[i].name;
			}
			return array;
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x00085B30 File Offset: 0x00083D30
		public int[] GetCustomControllerIds()
		{
			if (this.customControllers == null)
			{
				return null;
			}
			int[] array = new int[this.customControllers.Count];
			for (int i = 0; i < this.customControllers.Count; i++)
			{
				array[i] = this.customControllers[i].id;
			}
			return array;
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x00085B84 File Offset: 0x00083D84
		public Guid[] GetCustomControllerGuids()
		{
			if (this.customControllers == null)
			{
				return null;
			}
			Guid[] array = new Guid[this.customControllers.Count];
			for (int i = 0; i < this.customControllers.Count; i++)
			{
				array[i] = this.customControllers[i].typeGuid;
			}
			return array;
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x00024BAA File Offset: 0x00022DAA
		public CustomController_Editor GetCustomController(int index)
		{
			if (this.customControllers == null || index < 0 || index >= this.customControllers.Count)
			{
				return null;
			}
			return this.customControllers[index];
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x00085BDC File Offset: 0x00083DDC
		public CustomController_Editor GetCustomController(string name)
		{
			if (this.customControllers == null)
			{
				return null;
			}
			int num = this.IndexOfCustomController(name);
			if (num < 0)
			{
				return null;
			}
			return this.customControllers[num];
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x00085C10 File Offset: 0x00083E10
		public CustomController_Editor GetCustomControllerById(int id)
		{
			if (this.customControllers == null)
			{
				return null;
			}
			int num = this.IndexOfCustomController(id);
			if (num < 0)
			{
				return null;
			}
			return this.customControllers[num];
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x00085C44 File Offset: 0x00083E44
		public CustomController_Editor GetCustomControllerByHardwareTypeGuid(Guid hardwareTypeGuid)
		{
			if (this.customControllers == null)
			{
				return null;
			}
			int num = this.IndexOfCustomController(hardwareTypeGuid);
			if (num < 0)
			{
				return null;
			}
			return this.customControllers[num];
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x00085C78 File Offset: 0x00083E78
		public int GetCustomControllerId(string name)
		{
			if (this.customControllers == null)
			{
				return -1;
			}
			int num = this.IndexOfCustomController(name);
			if (num < 0)
			{
				return -1;
			}
			return this.customControllers[num].id;
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x00085CB0 File Offset: 0x00083EB0
		public int IndexOfCustomController(int id)
		{
			if (this.customControllers == null)
			{
				return -1;
			}
			for (int i = 0; i < this.customControllers.Count; i++)
			{
				if (this.customControllers[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x00085CF4 File Offset: 0x00083EF4
		public int IndexOfCustomController(string name)
		{
			if (name == null || name == string.Empty)
			{
				return -1;
			}
			if (this.customControllers == null)
			{
				return -1;
			}
			for (int i = 0; i < this.customControllers.Count; i++)
			{
				if (this.customControllers[i].name.Equals(name, 5))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x00085D50 File Offset: 0x00083F50
		public int IndexOfCustomController(Guid hardwareTypeGuid)
		{
			if (this.customControllers == null)
			{
				return -1;
			}
			for (int i = 0; i < this.customControllers.Count; i++)
			{
				if (this.customControllers[i].typeGuid == hardwareTypeGuid)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x00085D9C File Offset: 0x00083F9C
		public string GetCustomControllerNameById(int id)
		{
			if (this.customControllers != null)
			{
				for (int i = 0; i < this.customControllers.Count; i++)
				{
					if (this.customControllers[i].id == id)
					{
						return this.customControllers[i].name;
					}
				}
			}
			return "Unknown";
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x00024BD4 File Offset: 0x00022DD4
		public void AddControllerMapLayoutManagerRuleSet()
		{
			this.controllerMapLayoutManagerRuleSets.Add(this.JBzzCcRCVkQAZqaazXOSiOKLwvZN());
		}

		// Token: 0x06001C46 RID: 7238 RVA: 0x00024BE7 File Offset: 0x00022DE7
		public void InsertControllerMapLayoutManagerRuleSet(int index)
		{
			if (index < 0 || index >= this.controllerMapLayoutManagerRuleSets.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.controllerMapLayoutManagerRuleSets.Insert(index, this.JBzzCcRCVkQAZqaazXOSiOKLwvZN());
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x00085DF4 File Offset: 0x00083FF4
		public void DeleteControllerMapLayoutManagerRuleSet(int index)
		{
			if (this.controllerMapLayoutManagerRuleSets == null || index < 0 || index >= this.controllerMapLayoutManagerRuleSets.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int id = this.controllerMapLayoutManagerRuleSets[index].id;
			if (this.players != null)
			{
				for (int i = 0; i < this.players.Count; i++)
				{
					Player_Editor player_Editor = this.players[i];
					if (player_Editor != null)
					{
						List<Player_Editor.RuleSetMapping> ruleSets = player_Editor.controllerMapLayoutManagerSettings.ruleSets;
						if (ruleSets != null)
						{
							for (int j = ruleSets.Count - 1; j >= 0; j--)
							{
								if (ruleSets[j] != null && ruleSets[j].id == id)
								{
									ruleSets.RemoveAt(j);
								}
							}
						}
					}
				}
			}
			this.controllerMapLayoutManagerRuleSets.RemoveAt(index);
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x00024C18 File Offset: 0x00022E18
		public bool ReorderControllerMapLayoutManagerRuleSet(int index, bool offsetDown, bool offsetNow)
		{
			return ListTools.OffsetAtIndex<ControllerMapLayoutManager_RuleSet_Editor>(this.controllerMapLayoutManagerRuleSets, index, offsetDown, offsetNow);
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x00085EBC File Offset: 0x000840BC
		public void DuplicateControllerMapLayoutManagerRuleSet(int index)
		{
			if (this.controllerMapLayoutManagerRuleSets == null || index < 0 || index >= this.controllerMapLayoutManagerRuleSets.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			ControllerMapLayoutManager_RuleSet_Editor controllerMapLayoutManager_RuleSet_Editor = this.controllerMapLayoutManagerRuleSets[index].Clone();
			controllerMapLayoutManager_RuleSet_Editor.id = this.GetNewControllerMapLayoutManagerRuleSetId();
			controllerMapLayoutManager_RuleSet_Editor.name = StringTools.IterateName(controllerMapLayoutManager_RuleSet_Editor.name, -1, this.GetControllerMapLayoutManagerRuleSetNames());
			if (index == this.controllerMapLayoutManagerRuleSets.Count - 1)
			{
				this.controllerMapLayoutManagerRuleSets.Add(controllerMapLayoutManager_RuleSet_Editor);
				return;
			}
			this.controllerMapLayoutManagerRuleSets.Insert(index + 1, controllerMapLayoutManager_RuleSet_Editor);
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x00085F50 File Offset: 0x00084150
		public int GetControllerMapLayoutManagerRuleSetUsedCount(int id)
		{
			if (this.controllerMapLayoutManagerRuleSets == null)
			{
				return 0;
			}
			int num = 0;
			if (this.players != null)
			{
				for (int i = 0; i < this.players.Count; i++)
				{
					Player_Editor player_Editor = this.players[i];
					if (player_Editor != null)
					{
						List<Player_Editor.RuleSetMapping> ruleSets = player_Editor.controllerMapLayoutManagerSettings.ruleSets;
						if (ruleSets != null)
						{
							for (int j = ruleSets.Count - 1; j >= 0; j--)
							{
								if (ruleSets[j] != null && ruleSets[j].id == id)
								{
									num++;
								}
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x00085FDC File Offset: 0x000841DC
		public int GetControllerMapLayoutManagerRuleSetIndex(int id)
		{
			if (this.controllerMapLayoutManagerRuleSets == null)
			{
				return 0;
			}
			for (int i = 0; i < this.controllerMapLayoutManagerRuleSets.Count; i++)
			{
				if (this.controllerMapLayoutManagerRuleSets[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x00086020 File Offset: 0x00084220
		public string[] GetControllerMapLayoutManagerRuleSetNames()
		{
			if (this.controllerMapLayoutManagerRuleSets == null)
			{
				return null;
			}
			string[] array = new string[this.controllerMapLayoutManagerRuleSets.Count];
			for (int i = 0; i < this.controllerMapLayoutManagerRuleSets.Count; i++)
			{
				array[i] = this.controllerMapLayoutManagerRuleSets[i].name;
			}
			return array;
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x00086074 File Offset: 0x00084274
		public int[] GetControllerMapLayoutManagerRuleSetIds()
		{
			if (this.controllerMapLayoutManagerRuleSets == null)
			{
				return null;
			}
			int[] array = new int[this.controllerMapLayoutManagerRuleSets.Count];
			for (int i = 0; i < this.controllerMapLayoutManagerRuleSets.Count; i++)
			{
				array[i] = this.controllerMapLayoutManagerRuleSets[i].id;
			}
			return array;
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x00024C28 File Offset: 0x00022E28
		public ControllerMapLayoutManager_RuleSet_Editor GetControllerMapLayoutManagerRuleSet(int index)
		{
			if (this.controllerMapLayoutManagerRuleSets == null || index < 0 || index >= this.controllerMapLayoutManagerRuleSets.Count)
			{
				return null;
			}
			return this.controllerMapLayoutManagerRuleSets[index];
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x000860C8 File Offset: 0x000842C8
		public ControllerMapLayoutManager_RuleSet_Editor GetControllerMapLayoutManagerRuleSet(string name)
		{
			if (this.controllerMapLayoutManagerRuleSets == null)
			{
				return null;
			}
			int num = this.IndexOfControllerMapLayoutManagerRuleSet(name);
			if (num < 0)
			{
				return null;
			}
			return this.controllerMapLayoutManagerRuleSets[num];
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x000860FC File Offset: 0x000842FC
		public ControllerMapLayoutManager_RuleSet_Editor GetControllerMapLayoutManagerRuleSetById(int id)
		{
			if (this.controllerMapLayoutManagerRuleSets == null)
			{
				return null;
			}
			int num = this.IndexOfControllerMapLayoutManagerRuleSet(id);
			if (num < 0)
			{
				return null;
			}
			return this.controllerMapLayoutManagerRuleSets[num];
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x00086130 File Offset: 0x00084330
		public int GetControllerMapLayoutManagerRuleSetId(string name)
		{
			if (this.controllerMapLayoutManagerRuleSets == null)
			{
				return -1;
			}
			int num = this.IndexOfControllerMapLayoutManagerRuleSet(name);
			if (num < 0)
			{
				return -1;
			}
			return this.controllerMapLayoutManagerRuleSets[num].id;
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x00086168 File Offset: 0x00084368
		public int IndexOfControllerMapLayoutManagerRuleSet(int id)
		{
			if (this.controllerMapLayoutManagerRuleSets == null)
			{
				return -1;
			}
			for (int i = 0; i < this.controllerMapLayoutManagerRuleSets.Count; i++)
			{
				if (this.controllerMapLayoutManagerRuleSets[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x000861AC File Offset: 0x000843AC
		public int IndexOfControllerMapLayoutManagerRuleSet(string name)
		{
			if (name == null || name == string.Empty)
			{
				return -1;
			}
			if (this.controllerMapLayoutManagerRuleSets == null)
			{
				return -1;
			}
			for (int i = 0; i < this.controllerMapLayoutManagerRuleSets.Count; i++)
			{
				if (this.controllerMapLayoutManagerRuleSets[i].name.Equals(name, 5))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x00086208 File Offset: 0x00084408
		public string GetControllerMapLayoutManagerRuleSetNameById(int id)
		{
			if (this.controllerMapLayoutManagerRuleSets != null)
			{
				for (int i = 0; i < this.controllerMapLayoutManagerRuleSets.Count; i++)
				{
					if (this.controllerMapLayoutManagerRuleSets[i].id == id)
					{
						return this.controllerMapLayoutManagerRuleSets[i].name;
					}
				}
			}
			return "Unknown";
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x00024C52 File Offset: 0x00022E52
		public int GetControllerMapLayoutManagerRuleSetCount()
		{
			if (this.controllerMapLayoutManagerRuleSets == null)
			{
				return 0;
			}
			return this.controllerMapLayoutManagerRuleSets.Count;
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x00024C69 File Offset: 0x00022E69
		public void AddControllerMapEnablerRuleSet()
		{
			this.controllerMapEnablerRuleSets.Add(this.QttAJxKMYFhEwHuuEPEgBGIpmRLm());
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x00024C7C File Offset: 0x00022E7C
		public void InsertControllerMapEnablerRuleSet(int index)
		{
			if (index < 0 || index >= this.controllerMapEnablerRuleSets.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.controllerMapEnablerRuleSets.Insert(index, this.QttAJxKMYFhEwHuuEPEgBGIpmRLm());
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x00086260 File Offset: 0x00084460
		public void DeleteControllerMapEnablerRuleSet(int index)
		{
			if (this.controllerMapEnablerRuleSets == null || index < 0 || index >= this.controllerMapEnablerRuleSets.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int id = this.controllerMapEnablerRuleSets[index].id;
			if (this.players != null)
			{
				for (int i = 0; i < this.players.Count; i++)
				{
					Player_Editor player_Editor = this.players[i];
					if (player_Editor != null)
					{
						List<Player_Editor.RuleSetMapping> ruleSets = player_Editor.controllerMapEnablerSettings.ruleSets;
						if (ruleSets != null)
						{
							for (int j = ruleSets.Count - 1; j >= 0; j--)
							{
								if (ruleSets[j] != null && ruleSets[j].id == id)
								{
									ruleSets.RemoveAt(j);
								}
							}
						}
					}
				}
			}
			this.controllerMapEnablerRuleSets.RemoveAt(index);
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x00024CAD File Offset: 0x00022EAD
		public bool ReorderControllerMapEnablerRuleSet(int index, bool offsetDown, bool offsetNow)
		{
			return ListTools.OffsetAtIndex<ControllerMapEnabler_RuleSet_Editor>(this.controllerMapEnablerRuleSets, index, offsetDown, offsetNow);
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x00086328 File Offset: 0x00084528
		public void DuplicateControllerMapEnablerRuleSet(int index)
		{
			if (this.controllerMapEnablerRuleSets == null || index < 0 || index >= this.controllerMapEnablerRuleSets.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			ControllerMapEnabler_RuleSet_Editor controllerMapEnabler_RuleSet_Editor = this.controllerMapEnablerRuleSets[index].Clone();
			controllerMapEnabler_RuleSet_Editor.id = this.GetNewControllerMapEnablerRuleSetId();
			controllerMapEnabler_RuleSet_Editor.name = StringTools.IterateName(controllerMapEnabler_RuleSet_Editor.name, -1, this.GetControllerMapEnablerRuleSetNames());
			if (index == this.controllerMapEnablerRuleSets.Count - 1)
			{
				this.controllerMapEnablerRuleSets.Add(controllerMapEnabler_RuleSet_Editor);
				return;
			}
			this.controllerMapEnablerRuleSets.Insert(index + 1, controllerMapEnabler_RuleSet_Editor);
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x000863BC File Offset: 0x000845BC
		public int GetControllerMapEnablerRuleSetUsedCount(int id)
		{
			if (this.controllerMapEnablerRuleSets == null)
			{
				return 0;
			}
			int num = 0;
			if (this.players != null)
			{
				for (int i = 0; i < this.players.Count; i++)
				{
					Player_Editor player_Editor = this.players[i];
					if (player_Editor != null)
					{
						List<Player_Editor.RuleSetMapping> ruleSets = player_Editor.controllerMapEnablerSettings.ruleSets;
						if (ruleSets != null)
						{
							for (int j = ruleSets.Count - 1; j >= 0; j--)
							{
								if (ruleSets[j] != null && ruleSets[j].id == id)
								{
									num++;
								}
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x00086448 File Offset: 0x00084648
		public int GetControllerMapEnablerRuleSetIndex(int id)
		{
			if (this.controllerMapEnablerRuleSets == null)
			{
				return 0;
			}
			for (int i = 0; i < this.controllerMapEnablerRuleSets.Count; i++)
			{
				if (this.controllerMapEnablerRuleSets[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x0008648C File Offset: 0x0008468C
		public string[] GetControllerMapEnablerRuleSetNames()
		{
			if (this.controllerMapEnablerRuleSets == null)
			{
				return null;
			}
			string[] array = new string[this.controllerMapEnablerRuleSets.Count];
			for (int i = 0; i < this.controllerMapEnablerRuleSets.Count; i++)
			{
				array[i] = this.controllerMapEnablerRuleSets[i].name;
			}
			return array;
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x000864E0 File Offset: 0x000846E0
		public int[] GetControllerMapEnablerRuleSetIds()
		{
			if (this.controllerMapEnablerRuleSets == null)
			{
				return null;
			}
			int[] array = new int[this.controllerMapEnablerRuleSets.Count];
			for (int i = 0; i < this.controllerMapEnablerRuleSets.Count; i++)
			{
				array[i] = this.controllerMapEnablerRuleSets[i].id;
			}
			return array;
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x00024CBD File Offset: 0x00022EBD
		public ControllerMapEnabler_RuleSet_Editor GetControllerMapEnablerRuleSet(int index)
		{
			if (this.controllerMapEnablerRuleSets == null || index < 0 || index >= this.controllerMapEnablerRuleSets.Count)
			{
				return null;
			}
			return this.controllerMapEnablerRuleSets[index];
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x00086534 File Offset: 0x00084734
		public ControllerMapEnabler_RuleSet_Editor GetControllerMapEnablerRuleSet(string name)
		{
			if (this.controllerMapEnablerRuleSets == null)
			{
				return null;
			}
			int num = this.IndexOfControllerMapEnablerRuleSet(name);
			if (num < 0)
			{
				return null;
			}
			return this.controllerMapEnablerRuleSets[num];
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x00086568 File Offset: 0x00084768
		public ControllerMapEnabler_RuleSet_Editor GetControllerMapEnablerRuleSetById(int id)
		{
			if (this.controllerMapEnablerRuleSets == null)
			{
				return null;
			}
			int num = this.IndexOfControllerMapEnablerRuleSet(id);
			if (num < 0)
			{
				return null;
			}
			return this.controllerMapEnablerRuleSets[num];
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x0008659C File Offset: 0x0008479C
		public int GetControllerMapEnablerRuleSetId(string name)
		{
			if (this.controllerMapEnablerRuleSets == null)
			{
				return -1;
			}
			int num = this.IndexOfControllerMapEnablerRuleSet(name);
			if (num < 0)
			{
				return -1;
			}
			return this.controllerMapEnablerRuleSets[num].id;
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x000865D4 File Offset: 0x000847D4
		public int IndexOfControllerMapEnablerRuleSet(int id)
		{
			if (this.controllerMapEnablerRuleSets == null)
			{
				return -1;
			}
			for (int i = 0; i < this.controllerMapEnablerRuleSets.Count; i++)
			{
				if (this.controllerMapEnablerRuleSets[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x00086618 File Offset: 0x00084818
		public int IndexOfControllerMapEnablerRuleSet(string name)
		{
			if (name == null || name == string.Empty)
			{
				return -1;
			}
			if (this.controllerMapEnablerRuleSets == null)
			{
				return -1;
			}
			for (int i = 0; i < this.controllerMapEnablerRuleSets.Count; i++)
			{
				if (this.controllerMapEnablerRuleSets[i].name.Equals(name, 5))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x00086674 File Offset: 0x00084874
		public string GetControllerMapEnablerRuleSetNameById(int id)
		{
			if (this.controllerMapEnablerRuleSets != null)
			{
				for (int i = 0; i < this.controllerMapEnablerRuleSets.Count; i++)
				{
					if (this.controllerMapEnablerRuleSets[i].id == id)
					{
						return this.controllerMapEnablerRuleSets[i].name;
					}
				}
			}
			return "Unknown";
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x00024CE7 File Offset: 0x00022EE7
		public int GetControllerMapEnablerRuleSetCount()
		{
			if (this.controllerMapEnablerRuleSets == null)
			{
				return 0;
			}
			return this.controllerMapEnablerRuleSets.Count;
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x00024CFE File Offset: 0x00022EFE
		public int GetNewPlayerId()
		{
			int num = this.playerIdCounter;
			this.playerIdCounter++;
			return num;
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x00024D14 File Offset: 0x00022F14
		public int GetNewActionId()
		{
			int num = this.actionIdCounter;
			this.actionIdCounter++;
			return num;
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x00024D2A File Offset: 0x00022F2A
		public int GetNewActionCategoryId()
		{
			int num = this.actionCategoryIdCounter;
			this.actionCategoryIdCounter++;
			return num;
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x00024D40 File Offset: 0x00022F40
		public int GetNewInputBehaviorId()
		{
			int num = this.inputBehaviorIdCounter;
			this.inputBehaviorIdCounter++;
			return num;
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x00024D56 File Offset: 0x00022F56
		public int GetNewMapCategoryId()
		{
			int num = this.mapCategoryIdCounter;
			this.mapCategoryIdCounter++;
			return num;
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x00024D6C File Offset: 0x00022F6C
		public int GetNewJoystickLayoutId()
		{
			int num = this.joystickLayoutIdCounter;
			this.joystickLayoutIdCounter++;
			return num;
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x00024D82 File Offset: 0x00022F82
		public int GetNewKeyboardLayoutId()
		{
			int num = this.keyboardLayoutIdCounter;
			this.keyboardLayoutIdCounter++;
			return num;
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x00024D98 File Offset: 0x00022F98
		public int GetNewMouseLayoutId()
		{
			int num = this.mouseLayoutIdCounter;
			this.mouseLayoutIdCounter++;
			return num;
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x00024DAE File Offset: 0x00022FAE
		public int GetNewCustomControllerLayoutId()
		{
			int num = this.customControllerLayoutIdCounter;
			this.customControllerLayoutIdCounter++;
			return num;
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x00024DC4 File Offset: 0x00022FC4
		public int GetNewJoystickMapId()
		{
			int num = this.joystickMapIdCounter;
			this.joystickMapIdCounter++;
			return num;
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x00024DDA File Offset: 0x00022FDA
		public int GetNewKeyboardMapId()
		{
			int num = this.keyboardMapIdCounter;
			this.keyboardMapIdCounter++;
			return num;
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x00024DF0 File Offset: 0x00022FF0
		public int GetNewMouseMapId()
		{
			int num = this.mouseMapIdCounter;
			this.mouseMapIdCounter++;
			return num;
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x00024E06 File Offset: 0x00023006
		public int GetNewCustomControllerMapId()
		{
			int num = this.customControllerMapIdCounter;
			this.customControllerMapIdCounter++;
			return num;
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x00024E1C File Offset: 0x0002301C
		public int GetNewCustomControllerId()
		{
			int num = this.customControllerIdCounter;
			this.customControllerIdCounter++;
			return num;
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x00024E32 File Offset: 0x00023032
		public int GetNewControllerMapLayoutManagerRuleSetId()
		{
			int num = this.controllerMapLayoutManagerSetIdCounter;
			this.controllerMapLayoutManagerSetIdCounter++;
			return num;
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x00024E48 File Offset: 0x00023048
		public int GetNewControllerMapEnablerRuleSetId()
		{
			int num = this.controllerMapEnablerSetIdCounter;
			this.controllerMapEnablerSetIdCounter++;
			return num;
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x000866CC File Offset: 0x000848CC
		private Player_Editor iDyaoFGggcNMpjNlDMeCzYeJHuuB()
		{
			Player_Editor player_Editor = new Player_Editor();
			player_Editor.id = this.GetNewPlayerId();
			player_Editor.name = StringTools.IterateName("Player", -1, this.GetPlayerNames());
			player_Editor.descriptiveName = player_Editor.name;
			player_Editor.startPlaying = true;
			if (this.players.Count == 1)
			{
				player_Editor.assignMouseOnStart = true;
			}
			player_Editor.assignKeyboardOnStart = true;
			player_Editor.controllerMapEnablerSettings = new Player_Editor.ControllerMapEnablerSettings();
			player_Editor.controllerMapLayoutManagerSettings = new Player_Editor.ControllerMapLayoutManagerSettings();
			return player_Editor;
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x00086748 File Offset: 0x00084948
		private InputAction WPkVulnTRTSAQCyceGaMlyrqBarl()
		{
			InputAction inputAction = new InputAction();
			inputAction.id = this.GetNewActionId();
			inputAction.name = StringTools.IterateName("Action", -1, this.GetActionNames());
			inputAction.descriptiveName = inputAction.name;
			inputAction.type = InputActionType.Button;
			inputAction.userAssignable = true;
			inputAction.behaviorId = 0;
			return inputAction;
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x00024E5E File Offset: 0x0002305E
		private InputCategory bELiihLTQDDLVXjbJFioDKIkOMfL()
		{
			InputCategory inputCategory = new InputCategory();
			inputCategory.id = this.GetNewActionCategoryId();
			inputCategory.name = StringTools.IterateName("Category", -1, this.GetActionCategoryNames());
			inputCategory.descriptiveName = inputCategory.name;
			inputCategory.userAssignable = true;
			return inputCategory;
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x000867A0 File Offset: 0x000849A0
		private InputBehavior MpnJYasMVahwDZMDucTbgBUMHxIc()
		{
			return new InputBehavior
			{
				id = this.GetNewInputBehaviorId(),
				name = StringTools.IterateName("Behavior", -1, this.GetInputBehaviorNames()),
				digitalAxisSimulation = true,
				digitalAxisSnap = true,
				digitalAxisInstantReverse = false,
				digitalAxisGravity = 3f,
				digitalAxisSensitivity = 3f,
				mouseXYAxisMode = MouseXYAxisMode.MouseAxis,
				mouseXYAxisSensitivity = 1f,
				mouseOtherAxisMode = MouseOtherAxisMode.MouseAxis,
				mouseOtherAxisSensitivity = 1f,
				buttonDoublePressSpeed = 0.3f,
				buttonShortPressTime = 0.25f,
				buttonShortPressExpiresIn = 0f,
				buttonLongPressTime = 1f,
				buttonLongPressExpiresIn = 0f,
				buttonDeadZone = 0.5f,
				buttonDownBuffer = 0f
			};
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x00086874 File Offset: 0x00084A74
		private InputMapCategory MzYadVWESkIXOjcpKEahvLZkSZwc()
		{
			InputMapCategory inputMapCategory = new InputMapCategory();
			inputMapCategory.id = this.GetNewMapCategoryId();
			inputMapCategory.name = StringTools.IterateName("Category", -1, this.GetMapCategoryNames());
			inputMapCategory.descriptiveName = inputMapCategory.name;
			inputMapCategory.userAssignable = true;
			inputMapCategory.checkConflictsWithAllCategories = true;
			return inputMapCategory;
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x00024E9B File Offset: 0x0002309B
		private InputLayout HUaEokegjCjYXshXNYucFvUPahVQA()
		{
			InputLayout inputLayout = new InputLayout();
			inputLayout.id = this.GetNewJoystickLayoutId();
			inputLayout.name = StringTools.IterateName("Layout", -1, this.GetJoystickLayoutNames());
			inputLayout.descriptiveName = inputLayout.name;
			return inputLayout;
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x00024ED1 File Offset: 0x000230D1
		private InputLayout cqBQnIYvHLiyhvhbOzdiOdSETexG()
		{
			InputLayout inputLayout = new InputLayout();
			inputLayout.id = this.GetNewKeyboardLayoutId();
			inputLayout.name = StringTools.IterateName("Layout", -1, this.GetKeyboardLayoutNames());
			inputLayout.descriptiveName = inputLayout.name;
			return inputLayout;
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x00024F07 File Offset: 0x00023107
		private InputLayout COSZPdLtdZIvDMVuFLmhiggfDdTQ()
		{
			InputLayout inputLayout = new InputLayout();
			inputLayout.id = this.GetNewMouseLayoutId();
			inputLayout.name = StringTools.IterateName("Layout", -1, this.GetMouseLayoutNames());
			inputLayout.descriptiveName = inputLayout.name;
			return inputLayout;
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x00024F3D File Offset: 0x0002313D
		private InputLayout RwSRWGZkottcSkjQXwNmKjfYGVUG()
		{
			InputLayout inputLayout = new InputLayout();
			inputLayout.id = this.GetNewCustomControllerLayoutId();
			inputLayout.name = StringTools.IterateName("Layout", -1, this.GetCustomControllerLayoutNames());
			inputLayout.descriptiveName = inputLayout.name;
			return inputLayout;
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x000868C4 File Offset: 0x00084AC4
		private CustomController_Editor JiTeZRJveFwLDjLbSeiANpwEfKDT()
		{
			CustomController_Editor customController_Editor = new CustomController_Editor();
			customController_Editor.id = this.GetNewCustomControllerId();
			customController_Editor.typeGuid = Guid.NewGuid();
			customController_Editor.name = StringTools.IterateName("CustomController", -1, this.GetCustomControllerNames());
			customController_Editor.descriptiveName = customController_Editor.name;
			return customController_Editor;
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x00024F73 File Offset: 0x00023173
		private ControllerMapLayoutManager_RuleSet_Editor JBzzCcRCVkQAZqaazXOSiOKLwvZN()
		{
			return new ControllerMapLayoutManager_RuleSet_Editor
			{
				id = this.GetNewControllerMapLayoutManagerRuleSetId(),
				name = StringTools.IterateName("RuleSet", -1, this.GetControllerMapLayoutManagerRuleSetNames())
			};
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x00024F9D File Offset: 0x0002319D
		private ControllerMapEnabler_RuleSet_Editor QttAJxKMYFhEwHuuEPEgBGIpmRLm()
		{
			return new ControllerMapEnabler_RuleSet_Editor
			{
				id = this.GetNewControllerMapEnablerRuleSetId(),
				name = StringTools.IterateName("RuleSet", -1, this.GetControllerMapEnablerRuleSetNames())
			};
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x00086910 File Offset: 0x00084B10
		private ControllerMap_Editor UXbeuRvfHaJcdkFNwrVrbPJqNCPbb(List<ControllerMap_Editor> A_1, int A_2, int A_3)
		{
			if (A_1 == null)
			{
				return null;
			}
			for (int i = 0; i < A_1.Count; i++)
			{
				if (A_1[i].categoryId == A_2 && A_1[i].layoutId == A_3)
				{
					return A_1[i];
				}
			}
			return null;
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x0008695C File Offset: 0x00084B5C
		private ControllerMap_Editor gtaIKPDmVlAIxhIhXOGiquVmcQaA(List<ControllerMap_Editor> A_1, List<InputLayout> A_2, int A_3, int A_4, bool A_5)
		{
			ControllerMap_Editor controllerMap_Editor = this.UXbeuRvfHaJcdkFNwrVrbPJqNCPbb(A_1, A_3, A_4);
			if (controllerMap_Editor != null)
			{
				return controllerMap_Editor;
			}
			if (A_5)
			{
				controllerMap_Editor = this.BeCpguQUCxgglApbTJRuXAdRvyCg(A_1, A_2, A_3, A_4);
				if (controllerMap_Editor != null)
				{
					return controllerMap_Editor;
				}
			}
			return null;
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x00086990 File Offset: 0x00084B90
		private ControllerMap_Editor BeCpguQUCxgglApbTJRuXAdRvyCg(List<ControllerMap_Editor> A_1, List<InputLayout> A_2, int A_3, int A_4)
		{
			List<ControllerMap_Editor> list = ListTools.ShallowCopy<ControllerMap_Editor>(A_1);
			if (list != null && list.Count > 0)
			{
				this.MkEmQmXTelXhuEOEJqQkckJeHjDm(list, A_2);
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].categoryId == A_3)
					{
						return list[i];
					}
				}
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j].categoryId == 0)
					{
						return list[j];
					}
				}
			}
			return null;
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x00086A08 File Offset: 0x00084C08
		private void MkEmQmXTelXhuEOEJqQkckJeHjDm(List<ControllerMap_Editor> A_1, List<InputLayout> A_2)
		{
			UserData.lhKEaSiEJvybIORDvhmSkRcVvjXn lhKEaSiEJvybIORDvhmSkRcVvjXn = new UserData.lhKEaSiEJvybIORDvhmSkRcVvjXn();
			lhKEaSiEJvybIORDvhmSkRcVvjXn.XmqrsnjHzwYFJTdSYNjVGxAoOKGI = A_2;
			if (A_1 == null || lhKEaSiEJvybIORDvhmSkRcVvjXn.XmqrsnjHzwYFJTdSYNjVGxAoOKGI == null)
			{
				return;
			}
			A_1.Sort(new Comparison<ControllerMap_Editor>(lhKEaSiEJvybIORDvhmSkRcVvjXn.uXWBDkglXiPhtvZllGAAIihQxqVD));
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x00086A40 File Offset: 0x00084C40
		internal void ghcFXaeluEzFoqotslqiBdlfTausB()
		{
			this.TRvUaLrMncncNICwNGjxXhhpJuuS = new ReadOnlyCollection<Player_Editor>(this.players);
			this.QlYAgChVjXUzHYxnJoffqQWkTTvS = new ReadOnlyCollection<InputAction>(this.actions);
			this.BoxrfoMvTEWcHvULSeGMFTqTYAZb = new ReadOnlyCollection<InputCategory>(this.actionCategories);
			this.MIkTTejLEfxOrbnWcGnbfNPphzyZA = new ReadOnlyCollection<InputBehavior>(this.inputBehaviors);
			this.AGxBalrFbKrrMxxYKfraFfkBXywE = new ReadOnlyCollection<InputMapCategory>(this.mapCategories);
			this.uoCAxxqfvjTdDgMYQdNhEoMSFQMMA = new ReadOnlyCollection<InputLayout>(this.joystickLayouts);
			this.PmmANuAYmYicvNkYSAPQyjanYLtEA = new ReadOnlyCollection<InputLayout>(this.keyboardLayouts);
			this.YkNoAUYHEIIbwvmaKEfgsVFDeUAgA = new ReadOnlyCollection<InputLayout>(this.mouseLayouts);
			this.gzkxfbpuZQSFtVupQqRViqFzipxgA = new ReadOnlyCollection<InputLayout>(this.customControllerLayouts);
			this.jhhBAqthwFBOxghBNTcpxjtBgzkP = new ReadOnlyCollection<ControllerMap_Editor>(this.joystickMaps);
			this.NIocFEjMQZJBBbxYnVgGKVCidStc = new ReadOnlyCollection<ControllerMap_Editor>(this.keyboardMaps);
			this.PupaUqKIVGjadooIoLwryhjxAZTU = new ReadOnlyCollection<ControllerMap_Editor>(this.mouseMaps);
			this.MXGMuEdezfAVrPcInwNdBreNlbmQ = new ReadOnlyCollection<ControllerMap_Editor>(this.customControllerMaps);
			this.YolVfhTgkCGyHoEiWaarNFwtZxmK = new ReadOnlyCollection<ControllerMapLayoutManager_RuleSet_Editor>(this.controllerMapLayoutManagerRuleSets);
			this.YPBMpuOImNzENjZdkEJAjGqqFzBDA = new ReadOnlyCollection<ControllerMapEnabler_RuleSet_Editor>(this.controllerMapEnablerRuleSets);
			if (this.mapCategories != null)
			{
				for (int i = 0; i < this.mapCategories.Count; i++)
				{
					this.mapCategories[i].ghcFXaeluEzFoqotslqiBdlfTausB();
				}
			}
			this.containsActionDelegate = new Func<int, bool>(this.ContainsAction);
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x00024FC7 File Offset: 0x000231C7
		[CustomObfuscation(rename = false)]
		internal static UserData Merge(UserData orig, UserData other, bool preserveOrigIds)
		{
			return UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.rsdRbpYGHZUpHkNeYSsrbqAyjplp(orig, other, preserveOrigIds);
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x00024FD1 File Offset: 0x000231D1
		[CustomObfuscation(rename = false)]
		internal static UserData Compact(UserData orig)
		{
			return UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.rsdRbpYGHZUpHkNeYSsrbqAyjplp(orig, null, false);
		}

		// Token: 0x04001173 RID: 4467
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private ConfigVars configVars = new ConfigVars();

		// Token: 0x04001174 RID: 4468
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private List<Player_Editor> players = new List<Player_Editor>();

		// Token: 0x04001175 RID: 4469
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<InputAction> actions = new List<InputAction>();

		// Token: 0x04001176 RID: 4470
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<InputCategory> actionCategories = new List<InputCategory>();

		// Token: 0x04001177 RID: 4471
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private ActionCategoryMap actionCategoryMap = new ActionCategoryMap();

		// Token: 0x04001178 RID: 4472
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<InputBehavior> inputBehaviors = new List<InputBehavior>();

		// Token: 0x04001179 RID: 4473
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<InputMapCategory> mapCategories = new List<InputMapCategory>();

		// Token: 0x0400117A RID: 4474
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<InputLayout> joystickLayouts = new List<InputLayout>();

		// Token: 0x0400117B RID: 4475
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private List<InputLayout> keyboardLayouts = new List<InputLayout>();

		// Token: 0x0400117C RID: 4476
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private List<InputLayout> mouseLayouts = new List<InputLayout>();

		// Token: 0x0400117D RID: 4477
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<InputLayout> customControllerLayouts = new List<InputLayout>();

		// Token: 0x0400117E RID: 4478
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private List<ControllerMap_Editor> joystickMaps = new List<ControllerMap_Editor>();

		// Token: 0x0400117F RID: 4479
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<ControllerMap_Editor> keyboardMaps = new List<ControllerMap_Editor>();

		// Token: 0x04001180 RID: 4480
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<ControllerMap_Editor> mouseMaps = new List<ControllerMap_Editor>();

		// Token: 0x04001181 RID: 4481
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private List<ControllerMap_Editor> customControllerMaps = new List<ControllerMap_Editor>();

		// Token: 0x04001182 RID: 4482
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<CustomController_Editor> customControllers = new List<CustomController_Editor>();

		// Token: 0x04001183 RID: 4483
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<ControllerMapLayoutManager_RuleSet_Editor> controllerMapLayoutManagerRuleSets = new List<ControllerMapLayoutManager_RuleSet_Editor>();

		// Token: 0x04001184 RID: 4484
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<ControllerMapEnabler_RuleSet_Editor> controllerMapEnablerRuleSets = new List<ControllerMapEnabler_RuleSet_Editor>();

		// Token: 0x04001194 RID: 4500
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int playerIdCounter;

		// Token: 0x04001195 RID: 4501
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int actionIdCounter;

		// Token: 0x04001196 RID: 4502
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int actionCategoryIdCounter;

		// Token: 0x04001197 RID: 4503
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int inputBehaviorIdCounter;

		// Token: 0x04001198 RID: 4504
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int mapCategoryIdCounter;

		// Token: 0x04001199 RID: 4505
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int joystickLayoutIdCounter;

		// Token: 0x0400119A RID: 4506
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int keyboardLayoutIdCounter;

		// Token: 0x0400119B RID: 4507
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int mouseLayoutIdCounter;

		// Token: 0x0400119C RID: 4508
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int customControllerLayoutIdCounter;

		// Token: 0x0400119D RID: 4509
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int joystickMapIdCounter;

		// Token: 0x0400119E RID: 4510
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int keyboardMapIdCounter;

		// Token: 0x0400119F RID: 4511
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int mouseMapIdCounter;

		// Token: 0x040011A0 RID: 4512
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int customControllerMapIdCounter;

		// Token: 0x040011A1 RID: 4513
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int customControllerIdCounter;

		// Token: 0x040011A2 RID: 4514
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int controllerMapLayoutManagerSetIdCounter;

		// Token: 0x040011A3 RID: 4515
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int controllerMapEnablerSetIdCounter;

		// Token: 0x040011A4 RID: 4516
		private Func<int, bool> containsActionDelegate;

		// Token: 0x02000268 RID: 616
		private static class opBjCzInhdBkJeRcqNlcbHPIWnBs
		{
			// Token: 0x06001C8A RID: 7306 RVA: 0x00086B90 File Offset: 0x00084D90
			public static UserData rsdRbpYGHZUpHkNeYSsrbqAyjplp(UserData A_0, UserData A_1, bool A_2)
			{
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.UxykCnTYhPQKQtADonaMrjWccMQq uxykCnTYhPQKQtADonaMrjWccMQq = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.UxykCnTYhPQKQtADonaMrjWccMQq();
				if (A_0 == null)
				{
					throw new ArgumentNullException("orig");
				}
				A_0 = JsonTools.Clone<UserData>(A_0);
				A_1 = ((A_1 != null) ? JsonTools.Clone<UserData>(A_1) : null);
				uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM = (A_2 ? A_0 : new UserData(false));
				if (A_1 != null)
				{
					uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.configVars = JsonTools.Clone<ConfigVars>(A_1.configVars);
				}
				else
				{
					uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.configVars = JsonTools.Clone<ConfigVars>(A_0.configVars);
				}
				uxykCnTYhPQKQtADonaMrjWccMQq.DNfQKMaZoZSYsyasOhbNjysWkgvs = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<InputCategory>("Action Category", A_0.actionCategories, (A_1 != null) ? A_1.actionCategories : null, uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.actionCategories, A_2, uxykCnTYhPQKQtADonaMrjWccMQq.DNfQKMaZoZSYsyasOhbNjysWkgvs, new Func<InputCategory, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.vjMFVRYRLyTbiFOHlWKefkFpICiIA), new Func<InputCategory, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.eltYNVioUdGGfECJzbxlYdStaBOi), new Func<InputCategory, IList<InputCategory>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.XOKPuCkGhuIPgBwKoWjGFSoKKNig), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputCategory>, InputCategory>(uxykCnTYhPQKQtADonaMrjWccMQq.YeIjdgaKCGAuIDMlwXlIDymBGwEUb));
				uxykCnTYhPQKQtADonaMrjWccMQq.XgYgsMgpzykiakvzHiigjsRpFyDtA = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<InputBehavior>("Input Behavior", A_0.inputBehaviors, (A_1 != null) ? A_1.inputBehaviors : null, uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.inputBehaviors, A_2, uxykCnTYhPQKQtADonaMrjWccMQq.XgYgsMgpzykiakvzHiigjsRpFyDtA, new Func<InputBehavior, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.trsTELRvWzzJslPnvnGPgoqxRMKE), new Func<InputBehavior, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.RcAZKUhytOkvWPOWrmfBDovzuxIo), new Func<InputBehavior, IList<InputBehavior>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.VQVbslYfMlmkHTeEDeqzxqtmzwh), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputBehavior>, InputBehavior>(uxykCnTYhPQKQtADonaMrjWccMQq.BheaMlEDFmqNFBGKetSXhhOAeMHKB));
				uxykCnTYhPQKQtADonaMrjWccMQq.TdtHqUrAaOPNFTidUtoYHxwbarXl = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<InputAction>("Action", A_0.actions, (A_1 != null) ? A_1.actions : null, uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.actions, A_2, uxykCnTYhPQKQtADonaMrjWccMQq.TdtHqUrAaOPNFTidUtoYHxwbarXl, new Func<InputAction, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.HBUQtLwmuvcTrgCTAEdEHMcvNpLmA), new Func<InputAction, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.glSEDwFgoGKYSRAXMywBvazNoytt), new Func<InputAction, IList<InputAction>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.FKLtyQpPwsCcRfuNDRPrdLmJWHYp), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputAction>, InputAction>(uxykCnTYhPQKQtADonaMrjWccMQq.QgcbxwbZoKaJJkYwXEmrIKXnhHiT));
				uxykCnTYhPQKQtADonaMrjWccMQq.iZnWTfxsGwCsjwvhLHMyfsKzIXoG = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.CSYvHbsuJrmrlufPQflpvQVRfdxq csyvHbsuJrmrlufPQflpvQVRfdxq = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.CSYvHbsuJrmrlufPQflpvQVRfdxq();
				csyvHbsuJrmrlufPQflpvQVRfdxq.dBxIoZtmaqGfRkJwkZpJQzCuaWKCb = uxykCnTYhPQKQtADonaMrjWccMQq;
				csyvHbsuJrmrlufPQflpvQVRfdxq.nDzGXKKtSOYezvdQRPftUdXzFxIc = new List<int>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<InputMapCategory>("Map Category", A_0.mapCategories, (A_1 != null) ? A_1.mapCategories : null, csyvHbsuJrmrlufPQflpvQVRfdxq.dBxIoZtmaqGfRkJwkZpJQzCuaWKCb.InMEaNuwZgSdqrzxvikFDCYWEKXM.mapCategories, A_2, csyvHbsuJrmrlufPQflpvQVRfdxq.dBxIoZtmaqGfRkJwkZpJQzCuaWKCb.iZnWTfxsGwCsjwvhLHMyfsKzIXoG, new Func<InputMapCategory, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.KIVghaCiEuCatdrXwcOxgsQaKKTCA), new Func<InputMapCategory, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.uSFkqKfgVEdaTcRlNPAyMsIACaHTA), new Func<InputMapCategory, IList<InputMapCategory>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.UGRJiEmqpyIAlLUEyaZPwnvPAxcm), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputMapCategory>, InputMapCategory>(csyvHbsuJrmrlufPQflpvQVRfdxq.WTluXIgqnbuNJvkMJQxivmHQmdYx));
				for (int i = 0; i < csyvHbsuJrmrlufPQflpvQVRfdxq.nDzGXKKtSOYezvdQRPftUdXzFxIc.Count; i++)
				{
					int num = csyvHbsuJrmrlufPQflpvQVRfdxq.nDzGXKKtSOYezvdQRPftUdXzFxIc[i];
					InputMapCategory inputMapCategory = csyvHbsuJrmrlufPQflpvQVRfdxq.dBxIoZtmaqGfRkJwkZpJQzCuaWKCb.InMEaNuwZgSdqrzxvikFDCYWEKXM.mapCategories[num];
					for (int j = 0; j < inputMapCategory.LVnWxJNtpxlbfKhaKRltEKRpPcJA.Count; j++)
					{
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cYaODffAJyudZZnlqgxtyQuPQULg cYaODffAJyudZZnlqgxtyQuPQULg = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cYaODffAJyudZZnlqgxtyQuPQULg();
						cYaODffAJyudZZnlqgxtyQuPQULg.haAfkHMAxNrBfhyYtbIjadCzHKRgA = inputMapCategory.LVnWxJNtpxlbfKhaKRltEKRpPcJA[j];
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = csyvHbsuJrmrlufPQflpvQVRfdxq.dBxIoZtmaqGfRkJwkZpJQzCuaWKCb.iZnWTfxsGwCsjwvhLHMyfsKzIXoG.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(cYaODffAJyudZZnlqgxtyQuPQULg.fWTVCygSonJZwkqnxlWsFarKxXEq));
						inputMapCategory.LVnWxJNtpxlbfKhaKRltEKRpPcJA[j] = ((boykxMiTARFhOPlSnWvIhmKkPYhc != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
					}
				}
				uxykCnTYhPQKQtADonaMrjWccMQq.QJHltjeejFPMeRczmsvlqXgXincU = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<InputLayout>("Keyboard Layout", A_0.keyboardLayouts, (A_1 != null) ? A_1.keyboardLayouts : null, uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.keyboardLayouts, A_2, uxykCnTYhPQKQtADonaMrjWccMQq.QJHltjeejFPMeRczmsvlqXgXincU, new Func<InputLayout, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.mEpPmTkWbaChOBfvsNrlMzWLTCco), new Func<InputLayout, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.SqkUSVPkOEjnuCfoEDaaAelbkFBb), new Func<InputLayout, IList<InputLayout>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.uYCYJCJAfCTOxEZfrriLdWbhKiPb), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputLayout>, InputLayout>(uxykCnTYhPQKQtADonaMrjWccMQq.InwVUIrhsfiMgUaktCagWbsbjbRG));
				uxykCnTYhPQKQtADonaMrjWccMQq.WvqWlRDGoNXgqpqfKArHKIONOvGU = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<InputLayout>("Mouse Layout", A_0.mouseLayouts, (A_1 != null) ? A_1.mouseLayouts : null, uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.mouseLayouts, A_2, uxykCnTYhPQKQtADonaMrjWccMQq.WvqWlRDGoNXgqpqfKArHKIONOvGU, new Func<InputLayout, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.FsbHhBcGHyvNdosVnQeDeriQRVnv), new Func<InputLayout, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.CnjhqiqCdQTwKeIOrRTeywasAwyh), new Func<InputLayout, IList<InputLayout>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.uqJmRYWIjgptCgJKTTllsjQtVHPU), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputLayout>, InputLayout>(uxykCnTYhPQKQtADonaMrjWccMQq.bGktTLOwRiwWOatEIkvQQnwIHodh));
				uxykCnTYhPQKQtADonaMrjWccMQq.eUPsAgynNJFVgHapdQzsTSZuHuqk = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<InputLayout>("Joystick Layout", A_0.joystickLayouts, (A_1 != null) ? A_1.joystickLayouts : null, uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.joystickLayouts, A_2, uxykCnTYhPQKQtADonaMrjWccMQq.eUPsAgynNJFVgHapdQzsTSZuHuqk, new Func<InputLayout, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.MsLOCMSsCqfwaPYowTlHkwpHVkRk), new Func<InputLayout, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.ydudzXbppQMNyLGzppTtbFTzwrXcb), new Func<InputLayout, IList<InputLayout>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.adLkxHqxmMmYTOWGViKrUucapeMQ), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputLayout>, InputLayout>(uxykCnTYhPQKQtADonaMrjWccMQq.RMinjqUojHrOMyofgxnQnzFAhyhv));
				uxykCnTYhPQKQtADonaMrjWccMQq.dlCowjbAKXZIiANwlljaTrJtzEsq = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<InputLayout>("Custom Controller Layout", A_0.customControllerLayouts, (A_1 != null) ? A_1.customControllerLayouts : null, uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.customControllerLayouts, A_2, uxykCnTYhPQKQtADonaMrjWccMQq.dlCowjbAKXZIiANwlljaTrJtzEsq, new Func<InputLayout, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.hLdOvXDplUywDJrTXGVfKPjukmHp), new Func<InputLayout, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.ASXsNmjECYLsuJVocfHLtDXqWEam), new Func<InputLayout, IList<InputLayout>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.PeDVUYYlYGdflcrxyWKeQUHqNJY), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputLayout>, InputLayout>(uxykCnTYhPQKQtADonaMrjWccMQq.IzSScHSpniOgcoLeUINorTmAIWww));
				uxykCnTYhPQKQtADonaMrjWccMQq.hTkApTwGLBOBEVUcVurxwFQPxScw = new Func<ControllerType, List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>>(uxykCnTYhPQKQtADonaMrjWccMQq.iGEkKWCLtLZJJQQoWixMccphFDLJ);
				uxykCnTYhPQKQtADonaMrjWccMQq.LJTyFQMLOATospRUFXkpNMCpvjgF = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<CustomController_Editor>("Custom Controller", A_0.customControllers, (A_1 != null) ? A_1.customControllers : null, uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.customControllers, A_2, uxykCnTYhPQKQtADonaMrjWccMQq.LJTyFQMLOATospRUFXkpNMCpvjgF, new Func<CustomController_Editor, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.RQOUvETyfCSCpGlcIEwbAJDZNfZU), new Func<CustomController_Editor, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.UrNvbKhOwaUpUpshaFHejdnzwxNt), new Func<CustomController_Editor, IList<CustomController_Editor>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.hxhQQfcgqdMdPazdNjfXaIsfBajgA), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<CustomController_Editor>, CustomController_Editor>(uxykCnTYhPQKQtADonaMrjWccMQq.GBhhkIJPPajBrvNpGsfZTcVZYoYC));
				uxykCnTYhPQKQtADonaMrjWccMQq.MVdlPIqkZQRxNjxhoUBgkePKnywi = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<ControllerMapLayoutManager_RuleSet_Editor>("Layout Manager Set", A_0.controllerMapLayoutManagerRuleSets, (A_1 != null) ? A_1.controllerMapLayoutManagerRuleSets : null, uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.controllerMapLayoutManagerRuleSets, A_2, uxykCnTYhPQKQtADonaMrjWccMQq.MVdlPIqkZQRxNjxhoUBgkePKnywi, new Func<ControllerMapLayoutManager_RuleSet_Editor, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.qxylODzUbBTilgockLHhTNYxotdt), new Func<ControllerMapLayoutManager_RuleSet_Editor, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.uuocobXPbcOwHfrLjivmYZQIdAtc), new Func<ControllerMapLayoutManager_RuleSet_Editor, IList<ControllerMapLayoutManager_RuleSet_Editor>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.fbSsAqKhJwWdyBfeyhTycGfsAVdcb), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMapLayoutManager_RuleSet_Editor>, ControllerMapLayoutManager_RuleSet_Editor>(uxykCnTYhPQKQtADonaMrjWccMQq.kYFOPeXFgNaBuKmhDknsCXtwVagm));
				uxykCnTYhPQKQtADonaMrjWccMQq.JKJhTDefLyykopFCkVpthEjQjjmW = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<ControllerMapEnabler_RuleSet_Editor>("Controller Map Enabler Set", A_0.controllerMapEnablerRuleSets, (A_1 != null) ? A_1.controllerMapEnablerRuleSets : null, uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.controllerMapEnablerRuleSets, A_2, uxykCnTYhPQKQtADonaMrjWccMQq.JKJhTDefLyykopFCkVpthEjQjjmW, new Func<ControllerMapEnabler_RuleSet_Editor, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.VfmOjwdHVZTUjVgKIxJfgpKrEkzgA), new Func<ControllerMapEnabler_RuleSet_Editor, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.wmFeeqbqopaCWmnunyOMwPQJQnktA), new Func<ControllerMapEnabler_RuleSet_Editor, IList<ControllerMapEnabler_RuleSet_Editor>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.HGPzYaLTXzTDNIxHSqawuWZobqHV), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMapEnabler_RuleSet_Editor>, ControllerMapEnabler_RuleSet_Editor>(uxykCnTYhPQKQtADonaMrjWccMQq.CWKbVLrCSyXUJjMylViMoOxJbdvf));
				List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> list = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<Player_Editor>("Player", A_0.players, (A_1 != null) ? A_1.players : null, uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM.players, A_2, list, new Func<Player_Editor, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.GGcqgmkkBzawSUXtcZoLiilKugGF), new Func<Player_Editor, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.RHwpXLjqRQPypueCAIjHvGUpdaCAA), new Func<Player_Editor, IList<Player_Editor>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.XFIidPEVwUDTnrGcvGWpmowTdaTD), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<Player_Editor>, Player_Editor>(uxykCnTYhPQKQtADonaMrjWccMQq.wMyEZVUlznPrtNdUoLJRIyOMPvGP));
				List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> list2 = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.wpguJyezcdiJXXrSusbuYmimKooV wpguJyezcdiJXXrSusbuYmimKooV = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.wpguJyezcdiJXXrSusbuYmimKooV();
				wpguJyezcdiJXXrSusbuYmimKooV.BCLdQSkHNsEHRqECGdiIdaCIRhLM = uxykCnTYhPQKQtADonaMrjWccMQq;
				wpguJyezcdiJXXrSusbuYmimKooV.qaZtAyUTxSzqWHBpHjuCjBmMjAcY = wpguJyezcdiJXXrSusbuYmimKooV.BCLdQSkHNsEHRqECGdiIdaCIRhLM.QJHltjeejFPMeRczmsvlqXgXincU;
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<ControllerMap_Editor>("Keyboard Map", A_0.keyboardMaps, (A_1 != null) ? A_1.keyboardMaps : null, wpguJyezcdiJXXrSusbuYmimKooV.BCLdQSkHNsEHRqECGdiIdaCIRhLM.InMEaNuwZgSdqrzxvikFDCYWEKXM.keyboardMaps, A_2, list2, new Func<ControllerMap_Editor, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.kLFTAobCkUmcYLTtuhXJjMYxxrFH), new Func<ControllerMap_Editor, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.XxCxcODgAoMAGKGpATNVJVzsHLRu), new Func<ControllerMap_Editor, IList<ControllerMap_Editor>, int>(wpguJyezcdiJXXrSusbuYmimKooV.ycOBsfCGWPkQfYfScWfjeToLYOofA), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMap_Editor>, ControllerMap_Editor>(wpguJyezcdiJXXrSusbuYmimKooV.gzCydaOhmwRXlPdwMfUTfqRIDTxj));
				List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> list3 = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.HaXDheBSsSuMsrxDFKzOjtdxLgfhA haXDheBSsSuMsrxDFKzOjtdxLgfhA = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.HaXDheBSsSuMsrxDFKzOjtdxLgfhA();
				haXDheBSsSuMsrxDFKzOjtdxLgfhA.uYPNQVHIqRhiJmwBxhyMtbDDYfEN = uxykCnTYhPQKQtADonaMrjWccMQq;
				haXDheBSsSuMsrxDFKzOjtdxLgfhA.qaZtAyUTxSzqWHBpHjuCjBmMjAcY = haXDheBSsSuMsrxDFKzOjtdxLgfhA.uYPNQVHIqRhiJmwBxhyMtbDDYfEN.WvqWlRDGoNXgqpqfKArHKIONOvGU;
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<ControllerMap_Editor>("Mouse Map", A_0.mouseMaps, (A_1 != null) ? A_1.mouseMaps : null, haXDheBSsSuMsrxDFKzOjtdxLgfhA.uYPNQVHIqRhiJmwBxhyMtbDDYfEN.InMEaNuwZgSdqrzxvikFDCYWEKXM.mouseMaps, A_2, list3, new Func<ControllerMap_Editor, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.lCCRWdHYmroCztZhXRijXCufcaRJ), new Func<ControllerMap_Editor, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.wkJjEpjMeKhWIdWDBULJkuiQSXiT), new Func<ControllerMap_Editor, IList<ControllerMap_Editor>, int>(haXDheBSsSuMsrxDFKzOjtdxLgfhA.JZtWxxJDIqGhRWbhAqZDfCjdkJDI), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMap_Editor>, ControllerMap_Editor>(haXDheBSsSuMsrxDFKzOjtdxLgfhA.LkeplQMafitJiyYzrGMktbTIcDSi));
				List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> list4 = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.pmfEeaocKQXchkPrwPydhkSrWXzC pmfEeaocKQXchkPrwPydhkSrWXzC = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.pmfEeaocKQXchkPrwPydhkSrWXzC();
				pmfEeaocKQXchkPrwPydhkSrWXzC.RjOeSENPpnrZkaadfVLCpVRJRsBn = uxykCnTYhPQKQtADonaMrjWccMQq;
				pmfEeaocKQXchkPrwPydhkSrWXzC.qaZtAyUTxSzqWHBpHjuCjBmMjAcY = pmfEeaocKQXchkPrwPydhkSrWXzC.RjOeSENPpnrZkaadfVLCpVRJRsBn.eUPsAgynNJFVgHapdQzsTSZuHuqk;
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<ControllerMap_Editor>("Joystick Map", A_0.joystickMaps, (A_1 != null) ? A_1.joystickMaps : null, pmfEeaocKQXchkPrwPydhkSrWXzC.RjOeSENPpnrZkaadfVLCpVRJRsBn.InMEaNuwZgSdqrzxvikFDCYWEKXM.joystickMaps, A_2, list4, new Func<ControllerMap_Editor, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.psShARmKukREODdVbnHRHLcaKFhS), new Func<ControllerMap_Editor, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.bTysJnOkxxCOxSNPNqIyalVJPQpP), new Func<ControllerMap_Editor, IList<ControllerMap_Editor>, int>(pmfEeaocKQXchkPrwPydhkSrWXzC.rjldNsbAvZJQpJrwnheprALYxGFE), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMap_Editor>, ControllerMap_Editor>(pmfEeaocKQXchkPrwPydhkSrWXzC.LelBwMRilYbYsLcccfxvnmlngWVm));
				List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> list5 = new List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>();
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.GnkQpMouBkdgYINDoZamzZXIarOb gnkQpMouBkdgYINDoZamzZXIarOb = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.GnkQpMouBkdgYINDoZamzZXIarOb();
				gnkQpMouBkdgYINDoZamzZXIarOb.RjOAaYpjByLHKeTDLsxFNrxYDYZn = uxykCnTYhPQKQtADonaMrjWccMQq;
				gnkQpMouBkdgYINDoZamzZXIarOb.qaZtAyUTxSzqWHBpHjuCjBmMjAcY = gnkQpMouBkdgYINDoZamzZXIarOb.RjOAaYpjByLHKeTDLsxFNrxYDYZn.dlCowjbAKXZIiANwlljaTrJtzEsq;
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cHzNcikzvKSopShbiAVccvWFwWXh<ControllerMap_Editor>("Custom Controller Map", A_0.customControllerMaps, (A_1 != null) ? A_1.customControllerMaps : null, gnkQpMouBkdgYINDoZamzZXIarOb.RjOAaYpjByLHKeTDLsxFNrxYDYZn.InMEaNuwZgSdqrzxvikFDCYWEKXM.customControllerMaps, A_2, list5, new Func<ControllerMap_Editor, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.ocriJviDDNOvOdVAAFioLbPZGPKjB), new Func<ControllerMap_Editor, string>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.RFKYfqRRmBEahRCVRUVlavucfVwd), new Func<ControllerMap_Editor, IList<ControllerMap_Editor>, int>(gnkQpMouBkdgYINDoZamzZXIarOb.kUYLsJpOAUFrzzugAutzUpppcPni), new Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMap_Editor>, ControllerMap_Editor>(gnkQpMouBkdgYINDoZamzZXIarOb.DzNovQEwRcNOEBLvCfFLSyIjqrcx));
				return uxykCnTYhPQKQtADonaMrjWccMQq.InMEaNuwZgSdqrzxvikFDCYWEKXM;
			}

			// Token: 0x06001C8B RID: 7307 RVA: 0x00024FDB File Offset: 0x000231DB
			[Conditional("DEBUG_IMPORT")]
			private static void ySZhbMahIGAttDdWKZTDOAQfLQxOA(object A_0)
			{
				Logger.Log("[DEBUG_IMPORT] " + ((A_0 != null) ? A_0.ToString() : null));
			}

			// Token: 0x06001C8C RID: 7308 RVA: 0x00087758 File Offset: 0x00085958
			private static void PxwczXrIKxghMNDkeaBcEusJmzeEA<\u0001>(IList<\u0001> A_0, IList<\u0001> A_1, IList<\u0001> A_2, Func<\u0001, IList<\u0001>, int> A_3)
			{
				for (int i = 0; i < A_0.Count; i++)
				{
					A_2.Add(A_0[i]);
				}
				if (A_1 != null)
				{
					for (int j = 0; j < A_1.Count; j++)
					{
						\u0001 u = A_1[j];
						int num = A_3.Invoke(u, A_2);
						if (num >= 0)
						{
							A_2[num] = u;
						}
						else
						{
							A_2.Add(u);
						}
					}
				}
			}

			// Token: 0x06001C8D RID: 7309 RVA: 0x000877C0 File Offset: 0x000859C0
			private static void cHzNcikzvKSopShbiAVccvWFwWXh<\u0001>(string A_0, IList<\u0001> A_1, IList<\u0001> A_2, IList<\u0001> A_3, bool A_4, List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> A_5, Func<\u0001, int> A_6, Func<\u0001, string> A_7, Func<\u0001, IList<\u0001>, int> A_8, Func<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<\u0001>, \u0001> A_9) where \u0001 : class
			{
				UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.zQZAnYatXjTnhsaeNYMVEDpmMnaX<\u0001> zQZAnYatXjTnhsaeNYMVEDpmMnaX = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.zQZAnYatXjTnhsaeNYMVEDpmMnaX<\u0001>();
				zQZAnYatXjTnhsaeNYMVEDpmMnaX.wffMjCNeofxNzWvwOuzifZyDpzEA = A_6;
				for (int i = 0; i < A_1.Count; i++)
				{
					\u0001 u = A_1[i];
					if (A_4)
					{
						A_5.Add(new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc(zQZAnYatXjTnhsaeNYMVEDpmMnaX.wffMjCNeofxNzWvwOuzifZyDpzEA.Invoke(u), -1, zQZAnYatXjTnhsaeNYMVEDpmMnaX.wffMjCNeofxNzWvwOuzifZyDpzEA.Invoke(u)));
					}
					else
					{
						\u0001 u2 = A_9.Invoke(new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<\u0001>(u, default(\u0001), UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc.hmoXDYFWpTSYoBONvMSvMdiKgMBm.origId, A_3, false));
						A_5.Add(new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc(zQZAnYatXjTnhsaeNYMVEDpmMnaX.wffMjCNeofxNzWvwOuzifZyDpzEA.Invoke(u), -1, zQZAnYatXjTnhsaeNYMVEDpmMnaX.wffMjCNeofxNzWvwOuzifZyDpzEA.Invoke(u2)));
					}
				}
				if (A_2 != null)
				{
					for (int j = 0; j < A_2.Count; j++)
					{
						\u0001 u3 = A_2[j];
						int num = A_8.Invoke(u3, A_3);
						if (num >= 0)
						{
							UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.ZdfGXmSYLXTXQQIEdSONgTddMHjH<\u0001> zdfGXmSYLXTXQQIEdSONgTddMHjH = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.ZdfGXmSYLXTXQQIEdSONgTddMHjH<\u0001>();
							zdfGXmSYLXTXQQIEdSONgTddMHjH.dBxIoZtmaqGfRkJwkZpJQzCuaWKCb = zQZAnYatXjTnhsaeNYMVEDpmMnaX;
							\u0001 u4 = A_3[num];
							zdfGXmSYLXTXQQIEdSONgTddMHjH.ZDjFeRwAtyClwCpqyfcUUwifMlthA = A_9.Invoke(new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<\u0001>(u3, u4, UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc.hmoXDYFWpTSYoBONvMSvMdiKgMBm.otherId, A_3, true));
							A_5.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(zdfGXmSYLXTXQQIEdSONgTddMHjH.GcdkaFhQTLwsfprwOEMDQLwwgBeB)).haAfkHMAxNrBfhyYtbIjadCzHKRgA = zdfGXmSYLXTXQQIEdSONgTddMHjH.dBxIoZtmaqGfRkJwkZpJQzCuaWKCb.wffMjCNeofxNzWvwOuzifZyDpzEA.Invoke(u3);
							string text = ((!string.IsNullOrEmpty(A_7.Invoke(u3))) ? ("\"" + A_7.Invoke(u3) + "\"") : "");
							Logger.Log(A_0 + ((!string.IsNullOrEmpty(text)) ? (" " + text) : "") + " already exists. Imported data will replace original.");
						}
						else
						{
							\u0001 u5 = A_9.Invoke(new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<\u0001>(u3, default(\u0001), UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc.hmoXDYFWpTSYoBONvMSvMdiKgMBm.otherId, A_3, false));
							A_5.Add(new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc(-1, zQZAnYatXjTnhsaeNYMVEDpmMnaX.wffMjCNeofxNzWvwOuzifZyDpzEA.Invoke(u3), zQZAnYatXjTnhsaeNYMVEDpmMnaX.wffMjCNeofxNzWvwOuzifZyDpzEA.Invoke(u5)));
							string text2 = ((!string.IsNullOrEmpty(A_7.Invoke(u3))) ? ("\"" + A_7.Invoke(u3) + "\"") : "");
							Logger.Log("Imported new " + A_0 + ((!string.IsNullOrEmpty(text2)) ? (" " + text2) : "") + ".");
						}
					}
				}
			}

			// Token: 0x02000269 RID: 617
			[DefaultMember("Item")]
			private class boykxMiTARFhOPlSnWvIhmKkPYhc
			{
				// Token: 0x170005FC RID: 1532
				// (get) Token: 0x06001C8E RID: 7310 RVA: 0x00024FF8 File Offset: 0x000231F8
				// (set) Token: 0x06001C8F RID: 7311 RVA: 0x00025028 File Offset: 0x00023228
				public int ayfqrNCqXSxHiObArMAqAekDfwDfA
				{
					get
					{
						switch (A_1)
						{
						case UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc.hmoXDYFWpTSYoBONvMSvMdiKgMBm.origId:
							return this.bEthOTLmDzjXqijufKQsfYUPfyrFb;
						case UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc.hmoXDYFWpTSYoBONvMSvMdiKgMBm.otherId:
							return this.haAfkHMAxNrBfhyYtbIjadCzHKRgA;
						case UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc.hmoXDYFWpTSYoBONvMSvMdiKgMBm.finalId:
							return this.IxFGvVXiWlqBgJqhkbJdpGUKEOwY;
						default:
							throw new NotImplementedException();
						}
					}
					set
					{
						switch (A_1)
						{
						case UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc.hmoXDYFWpTSYoBONvMSvMdiKgMBm.origId:
							this.bEthOTLmDzjXqijufKQsfYUPfyrFb = value;
							return;
						case UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc.hmoXDYFWpTSYoBONvMSvMdiKgMBm.otherId:
							this.haAfkHMAxNrBfhyYtbIjadCzHKRgA = value;
							return;
						case UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc.hmoXDYFWpTSYoBONvMSvMdiKgMBm.finalId:
							this.IxFGvVXiWlqBgJqhkbJdpGUKEOwY = value;
							return;
						default:
							throw new NotImplementedException();
						}
					}
				}

				// Token: 0x06001C90 RID: 7312 RVA: 0x0002505B File Offset: 0x0002325B
				public boykxMiTARFhOPlSnWvIhmKkPYhc(int A_1, int A_2, int A_3)
				{
					this.bEthOTLmDzjXqijufKQsfYUPfyrFb = A_1;
					this.haAfkHMAxNrBfhyYtbIjadCzHKRgA = A_2;
					this.IxFGvVXiWlqBgJqhkbJdpGUKEOwY = A_3;
				}

				// Token: 0x06001C91 RID: 7313 RVA: 0x00087A08 File Offset: 0x00085C08
				public override string CFkORLyqqSbsltjGygjoOQMOMZnI()
				{
					return "" + StringTools.WriteVar("origId", this.bEthOTLmDzjXqijufKQsfYUPfyrFb) + StringTools.WriteVar("otherId", this.haAfkHMAxNrBfhyYtbIjadCzHKRgA) + StringTools.WriteVar("finalId", this.IxFGvVXiWlqBgJqhkbJdpGUKEOwY);
				}

				// Token: 0x040011A5 RID: 4517
				public int bEthOTLmDzjXqijufKQsfYUPfyrFb;

				// Token: 0x040011A6 RID: 4518
				public int haAfkHMAxNrBfhyYtbIjadCzHKRgA;

				// Token: 0x040011A7 RID: 4519
				public int IxFGvVXiWlqBgJqhkbJdpGUKEOwY;

				// Token: 0x0200026A RID: 618
				public enum hmoXDYFWpTSYoBONvMSvMdiKgMBm
				{
					// Token: 0x040011A9 RID: 4521
					origId,
					// Token: 0x040011AA RID: 4522
					otherId,
					// Token: 0x040011AB RID: 4523
					finalId
				}
			}

			// Token: 0x0200026B RID: 619
			private class PxQOVieSnNVyAsQzkiwaFCTrepFGA<\u0001>
			{
				// Token: 0x06001C92 RID: 7314 RVA: 0x00025078 File Offset: 0x00023278
				public PxQOVieSnNVyAsQzkiwaFCTrepFGA(\u0001 A_1, \u0001 A_2, UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc.hmoXDYFWpTSYoBONvMSvMdiKgMBm A_3, IList<\u0001> A_4, bool A_5)
				{
					this.RYNQfEXmdoBaUhBdwEDArUMkBuFf = A_1;
					this.MQceINxcWKRlzYfsUKwchvqcDbg = A_2;
					this.DeEYqqFcdUXTXhBjXPJJEkLONLes = A_3;
					this.aDHnqbshvOjeBAQIQmOZbAFxxDON = A_4;
					this.nqwkdcvDfcaNFsblVaoyzEpMdvXBA = A_5;
				}

				// Token: 0x040011AC RID: 4524
				public \u0001 RYNQfEXmdoBaUhBdwEDArUMkBuFf;

				// Token: 0x040011AD RID: 4525
				public \u0001 MQceINxcWKRlzYfsUKwchvqcDbg;

				// Token: 0x040011AE RID: 4526
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc.hmoXDYFWpTSYoBONvMSvMdiKgMBm DeEYqqFcdUXTXhBjXPJJEkLONLes;

				// Token: 0x040011AF RID: 4527
				public IList<\u0001> aDHnqbshvOjeBAQIQmOZbAFxxDON;

				// Token: 0x040011B0 RID: 4528
				public bool nqwkdcvDfcaNFsblVaoyzEpMdvXBA;
			}

			// Token: 0x0200026C RID: 620
			[CompilerGenerated]
			[Serializable]
			private sealed class fhEGslMnsHSJWFzjsEVApVpIcsoM
			{
				// Token: 0x06001C95 RID: 7317 RVA: 0x000250B1 File Offset: 0x000232B1
				internal int vjMFVRYRLyTbiFOHlWKefkFpICiIA(InputCategory A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001C96 RID: 7318 RVA: 0x000250B9 File Offset: 0x000232B9
				internal string eltYNVioUdGGfECJzbxlYdStaBOi(InputCategory A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001C97 RID: 7319 RVA: 0x00087A68 File Offset: 0x00085C68
				internal int XOKPuCkGhuIPgBwKoWjGFSoKKNig(InputCategory A_1, IList<InputCategory> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (string.Equals(A_1.name, A_2[i].name, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001C98 RID: 7320 RVA: 0x000250C1 File Offset: 0x000232C1
				internal int trsTELRvWzzJslPnvnGPgoqxRMKE(InputBehavior A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001C99 RID: 7321 RVA: 0x000250C9 File Offset: 0x000232C9
				internal string RcAZKUhytOkvWPOWrmfBDovzuxIo(InputBehavior A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001C9A RID: 7322 RVA: 0x00087AA4 File Offset: 0x00085CA4
				internal int VQVbslYfMlmkHTeEDeqzxqtmzwh(InputBehavior A_1, IList<InputBehavior> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (string.Equals(A_1.name, A_2[i].name, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001C9B RID: 7323 RVA: 0x000250D1 File Offset: 0x000232D1
				internal int HBUQtLwmuvcTrgCTAEdEHMcvNpLmA(InputAction A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001C9C RID: 7324 RVA: 0x000250D9 File Offset: 0x000232D9
				internal string glSEDwFgoGKYSRAXMywBvazNoytt(InputAction A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001C9D RID: 7325 RVA: 0x00087AE0 File Offset: 0x00085CE0
				internal int FKLtyQpPwsCcRfuNDRPrdLmJWHYp(InputAction A_1, IList<InputAction> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (string.Equals(A_1.name, A_2[i].name, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001C9E RID: 7326 RVA: 0x000250B1 File Offset: 0x000232B1
				internal int KIVghaCiEuCatdrXwcOxgsQaKKTCA(InputMapCategory A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001C9F RID: 7327 RVA: 0x000250B9 File Offset: 0x000232B9
				internal string uSFkqKfgVEdaTcRlNPAyMsIACaHTA(InputMapCategory A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CA0 RID: 7328 RVA: 0x00087B1C File Offset: 0x00085D1C
				internal int UGRJiEmqpyIAlLUEyaZPwnvPAxcm(InputMapCategory A_1, IList<InputMapCategory> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (string.Equals(A_1.name, A_2[i].name, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CA1 RID: 7329 RVA: 0x000250E1 File Offset: 0x000232E1
				internal int mEpPmTkWbaChOBfvsNrlMzWLTCco(InputLayout A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001CA2 RID: 7330 RVA: 0x000250E9 File Offset: 0x000232E9
				internal string SqkUSVPkOEjnuCfoEDaaAelbkFBb(InputLayout A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CA3 RID: 7331 RVA: 0x00087B58 File Offset: 0x00085D58
				internal int uYCYJCJAfCTOxEZfrriLdWbhKiPb(InputLayout A_1, IList<InputLayout> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (string.Equals(A_1.name, A_2[i].name, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CA4 RID: 7332 RVA: 0x000250E1 File Offset: 0x000232E1
				internal int FsbHhBcGHyvNdosVnQeDeriQRVnv(InputLayout A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001CA5 RID: 7333 RVA: 0x000250E9 File Offset: 0x000232E9
				internal string CnjhqiqCdQTwKeIOrRTeywasAwyh(InputLayout A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CA6 RID: 7334 RVA: 0x00087B58 File Offset: 0x00085D58
				internal int uqJmRYWIjgptCgJKTTllsjQtVHPU(InputLayout A_1, IList<InputLayout> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (string.Equals(A_1.name, A_2[i].name, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CA7 RID: 7335 RVA: 0x000250E1 File Offset: 0x000232E1
				internal int MsLOCMSsCqfwaPYowTlHkwpHVkRk(InputLayout A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001CA8 RID: 7336 RVA: 0x000250E9 File Offset: 0x000232E9
				internal string ydudzXbppQMNyLGzppTtbFTzwrXcb(InputLayout A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CA9 RID: 7337 RVA: 0x00087B58 File Offset: 0x00085D58
				internal int adLkxHqxmMmYTOWGViKrUucapeMQ(InputLayout A_1, IList<InputLayout> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (string.Equals(A_1.name, A_2[i].name, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CAA RID: 7338 RVA: 0x000250E1 File Offset: 0x000232E1
				internal int hLdOvXDplUywDJrTXGVfKPjukmHp(InputLayout A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001CAB RID: 7339 RVA: 0x000250E9 File Offset: 0x000232E9
				internal string ASXsNmjECYLsuJVocfHLtDXqWEam(InputLayout A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CAC RID: 7340 RVA: 0x00087B58 File Offset: 0x00085D58
				internal int PeDVUYYlYGdflcrxyWKeQUHqNJY(InputLayout A_1, IList<InputLayout> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (string.Equals(A_1.name, A_2[i].name, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CAD RID: 7341 RVA: 0x000250F1 File Offset: 0x000232F1
				internal int RQOUvETyfCSCpGlcIEwbAJDZNfZU(CustomController_Editor A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001CAE RID: 7342 RVA: 0x000250F9 File Offset: 0x000232F9
				internal string UrNvbKhOwaUpUpshaFHejdnzwxNt(CustomController_Editor A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CAF RID: 7343 RVA: 0x00087B94 File Offset: 0x00085D94
				internal int hxhQQfcgqdMdPazdNjfXaIsfBajgA(CustomController_Editor A_1, IList<CustomController_Editor> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (string.Equals(A_1.name, A_2[i].name, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CB0 RID: 7344 RVA: 0x00025101 File Offset: 0x00023301
				internal int qxylODzUbBTilgockLHhTNYxotdt(ControllerMapLayoutManager_RuleSet_Editor A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001CB1 RID: 7345 RVA: 0x00025109 File Offset: 0x00023309
				internal string uuocobXPbcOwHfrLjivmYZQIdAtc(ControllerMapLayoutManager_RuleSet_Editor A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CB2 RID: 7346 RVA: 0x00087BD0 File Offset: 0x00085DD0
				internal int fbSsAqKhJwWdyBfeyhTycGfsAVdcb(ControllerMapLayoutManager_RuleSet_Editor A_1, IList<ControllerMapLayoutManager_RuleSet_Editor> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (string.Equals(A_1.name, A_2[i].name, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CB3 RID: 7347 RVA: 0x00025111 File Offset: 0x00023311
				internal int VfmOjwdHVZTUjVgKIxJfgpKrEkzgA(ControllerMapEnabler_RuleSet_Editor A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001CB4 RID: 7348 RVA: 0x00025119 File Offset: 0x00023319
				internal string wmFeeqbqopaCWmnunyOMwPQJQnktA(ControllerMapEnabler_RuleSet_Editor A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CB5 RID: 7349 RVA: 0x00087C0C File Offset: 0x00085E0C
				internal int HGPzYaLTXzTDNIxHSqawuWZobqHV(ControllerMapEnabler_RuleSet_Editor A_1, IList<ControllerMapEnabler_RuleSet_Editor> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (string.Equals(A_1.name, A_2[i].name, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CB6 RID: 7350 RVA: 0x00025121 File Offset: 0x00023321
				internal int GGcqgmkkBzawSUXtcZoLiilKugGF(Player_Editor A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001CB7 RID: 7351 RVA: 0x00025129 File Offset: 0x00023329
				internal string RHwpXLjqRQPypueCAIjHvGUpdaCAA(Player_Editor A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CB8 RID: 7352 RVA: 0x00087C48 File Offset: 0x00085E48
				internal int XFIidPEVwUDTnrGcvGWpmowTdaTD(Player_Editor A_1, IList<Player_Editor> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (string.Equals(A_1.name, A_2[i].name, 5))
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CB9 RID: 7353 RVA: 0x00087C84 File Offset: 0x00085E84
				internal int DzWJHIEIpFajvPLpTonnZNIJexln(Player_Editor.Mapping A_1, IList<Player_Editor.Mapping> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (A_2[i].categoryId == A_1.categoryId && A_2[i].layoutId == A_1.layoutId)
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CBA RID: 7354 RVA: 0x00087CD0 File Offset: 0x00085ED0
				internal int rBIkKXgmAkEuVQiPYGJfNccBilom(Player_Editor.CreateControllerInfo A_1, IList<Player_Editor.CreateControllerInfo> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (A_2[i].sourceId == A_1.sourceId)
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CBB RID: 7355 RVA: 0x00025131 File Offset: 0x00023331
				internal int kLFTAobCkUmcYLTtuhXJjMYxxrFH(ControllerMap_Editor A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001CBC RID: 7356 RVA: 0x00025139 File Offset: 0x00023339
				internal string XxCxcODgAoMAGKGpATNVJVzsHLRu(ControllerMap_Editor A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CBD RID: 7357 RVA: 0x00087D08 File Offset: 0x00085F08
				internal int FxjNthBsmoYdXskLjhpCOYAHLJDC(ActionElementMap A_1, IList<ActionElementMap> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (A_2[i]._keyboardKeyCode == A_1._keyboardKeyCode && A_2[i]._modifierKey1 == A_1._modifierKey1 && A_2[i]._modifierKey2 == A_1._modifierKey2 && A_2[i]._modifierKey3 == A_1._modifierKey3 && A_2[i]._axisContribution == A_1._axisContribution && A_2[i]._actionId == A_1._actionId)
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CBE RID: 7358 RVA: 0x00025131 File Offset: 0x00023331
				internal int lCCRWdHYmroCztZhXRijXCufcaRJ(ControllerMap_Editor A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001CBF RID: 7359 RVA: 0x00025139 File Offset: 0x00023339
				internal string wkJjEpjMeKhWIdWDBULJkuiQSXiT(ControllerMap_Editor A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CC0 RID: 7360 RVA: 0x00087DA4 File Offset: 0x00085FA4
				internal int gDPmFstyXoJljyxjmheNxNjFmdkr(ActionElementMap A_1, IList<ActionElementMap> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (A_2[i]._elementIdentifierId == A_1._elementIdentifierId && A_2[i]._axisRange == A_1._axisRange && A_2[i]._axisContribution == A_1._axisContribution && A_2[i]._actionId == A_1._actionId)
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CC1 RID: 7361 RVA: 0x00025131 File Offset: 0x00023331
				internal int psShARmKukREODdVbnHRHLcaKFhS(ControllerMap_Editor A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001CC2 RID: 7362 RVA: 0x00025139 File Offset: 0x00023339
				internal string bTysJnOkxxCOxSNPNqIyalVJPQpP(ControllerMap_Editor A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CC3 RID: 7363 RVA: 0x00087DA4 File Offset: 0x00085FA4
				internal int TpbZLuvgPzDDmGTdsHAsQRwmlauI(ActionElementMap A_1, IList<ActionElementMap> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (A_2[i]._elementIdentifierId == A_1._elementIdentifierId && A_2[i]._axisRange == A_1._axisRange && A_2[i]._axisContribution == A_1._axisContribution && A_2[i]._actionId == A_1._actionId)
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CC4 RID: 7364 RVA: 0x00025131 File Offset: 0x00023331
				internal int ocriJviDDNOvOdVAAFioLbPZGPKjB(ControllerMap_Editor A_1)
				{
					return A_1.id;
				}

				// Token: 0x06001CC5 RID: 7365 RVA: 0x00025139 File Offset: 0x00023339
				internal string RFKYfqRRmBEahRCVRUVlavucfVwd(ControllerMap_Editor A_1)
				{
					return A_1.name;
				}

				// Token: 0x06001CC6 RID: 7366 RVA: 0x00087DA4 File Offset: 0x00085FA4
				internal int yXUsFoOKcfxpulTayibUZyrTEVAF(ActionElementMap A_1, IList<ActionElementMap> A_2)
				{
					for (int i = 0; i < A_2.Count; i++)
					{
						if (A_2[i]._elementIdentifierId == A_1._elementIdentifierId && A_2[i]._axisRange == A_1._axisRange && A_2[i]._axisContribution == A_1._axisContribution && A_2[i]._actionId == A_1._actionId)
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x040011B1 RID: 4529
				public static readonly UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM <>9 = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM();

				// Token: 0x040011B2 RID: 4530
				public static Func<InputCategory, int> <>9__0_0;

				// Token: 0x040011B3 RID: 4531
				public static Func<InputCategory, string> <>9__0_1;

				// Token: 0x040011B4 RID: 4532
				public static Func<InputCategory, IList<InputCategory>, int> <>9__0_2;

				// Token: 0x040011B5 RID: 4533
				public static Func<InputBehavior, int> <>9__0_4;

				// Token: 0x040011B6 RID: 4534
				public static Func<InputBehavior, string> <>9__0_5;

				// Token: 0x040011B7 RID: 4535
				public static Func<InputBehavior, IList<InputBehavior>, int> <>9__0_6;

				// Token: 0x040011B8 RID: 4536
				public static Func<InputAction, int> <>9__0_8;

				// Token: 0x040011B9 RID: 4537
				public static Func<InputAction, string> <>9__0_9;

				// Token: 0x040011BA RID: 4538
				public static Func<InputAction, IList<InputAction>, int> <>9__0_10;

				// Token: 0x040011BB RID: 4539
				public static Func<InputMapCategory, int> <>9__0_47;

				// Token: 0x040011BC RID: 4540
				public static Func<InputMapCategory, string> <>9__0_48;

				// Token: 0x040011BD RID: 4541
				public static Func<InputMapCategory, IList<InputMapCategory>, int> <>9__0_49;

				// Token: 0x040011BE RID: 4542
				public static Func<InputLayout, int> <>9__0_12;

				// Token: 0x040011BF RID: 4543
				public static Func<InputLayout, string> <>9__0_13;

				// Token: 0x040011C0 RID: 4544
				public static Func<InputLayout, IList<InputLayout>, int> <>9__0_14;

				// Token: 0x040011C1 RID: 4545
				public static Func<InputLayout, int> <>9__0_16;

				// Token: 0x040011C2 RID: 4546
				public static Func<InputLayout, string> <>9__0_17;

				// Token: 0x040011C3 RID: 4547
				public static Func<InputLayout, IList<InputLayout>, int> <>9__0_18;

				// Token: 0x040011C4 RID: 4548
				public static Func<InputLayout, int> <>9__0_20;

				// Token: 0x040011C5 RID: 4549
				public static Func<InputLayout, string> <>9__0_21;

				// Token: 0x040011C6 RID: 4550
				public static Func<InputLayout, IList<InputLayout>, int> <>9__0_22;

				// Token: 0x040011C7 RID: 4551
				public static Func<InputLayout, int> <>9__0_24;

				// Token: 0x040011C8 RID: 4552
				public static Func<InputLayout, string> <>9__0_25;

				// Token: 0x040011C9 RID: 4553
				public static Func<InputLayout, IList<InputLayout>, int> <>9__0_26;

				// Token: 0x040011CA RID: 4554
				public static Func<CustomController_Editor, int> <>9__0_29;

				// Token: 0x040011CB RID: 4555
				public static Func<CustomController_Editor, string> <>9__0_30;

				// Token: 0x040011CC RID: 4556
				public static Func<CustomController_Editor, IList<CustomController_Editor>, int> <>9__0_31;

				// Token: 0x040011CD RID: 4557
				public static Func<ControllerMapLayoutManager_RuleSet_Editor, int> <>9__0_33;

				// Token: 0x040011CE RID: 4558
				public static Func<ControllerMapLayoutManager_RuleSet_Editor, string> <>9__0_34;

				// Token: 0x040011CF RID: 4559
				public static Func<ControllerMapLayoutManager_RuleSet_Editor, IList<ControllerMapLayoutManager_RuleSet_Editor>, int> <>9__0_35;

				// Token: 0x040011D0 RID: 4560
				public static Func<ControllerMapEnabler_RuleSet_Editor, int> <>9__0_37;

				// Token: 0x040011D1 RID: 4561
				public static Func<ControllerMapEnabler_RuleSet_Editor, string> <>9__0_38;

				// Token: 0x040011D2 RID: 4562
				public static Func<ControllerMapEnabler_RuleSet_Editor, IList<ControllerMapEnabler_RuleSet_Editor>, int> <>9__0_39;

				// Token: 0x040011D3 RID: 4563
				public static Func<Player_Editor, int> <>9__0_41;

				// Token: 0x040011D4 RID: 4564
				public static Func<Player_Editor, string> <>9__0_42;

				// Token: 0x040011D5 RID: 4565
				public static Func<Player_Editor, IList<Player_Editor>, int> <>9__0_43;

				// Token: 0x040011D6 RID: 4566
				public static Func<Player_Editor.Mapping, IList<Player_Editor.Mapping>, int> <>9__0_64;

				// Token: 0x040011D7 RID: 4567
				public static Func<Player_Editor.CreateControllerInfo, IList<Player_Editor.CreateControllerInfo>, int> <>9__0_65;

				// Token: 0x040011D8 RID: 4568
				public static Func<ControllerMap_Editor, int> <>9__0_66;

				// Token: 0x040011D9 RID: 4569
				public static Func<ControllerMap_Editor, string> <>9__0_67;

				// Token: 0x040011DA RID: 4570
				public static Func<ActionElementMap, IList<ActionElementMap>, int> <>9__0_75;

				// Token: 0x040011DB RID: 4571
				public static Func<ControllerMap_Editor, int> <>9__0_76;

				// Token: 0x040011DC RID: 4572
				public static Func<ControllerMap_Editor, string> <>9__0_77;

				// Token: 0x040011DD RID: 4573
				public static Func<ActionElementMap, IList<ActionElementMap>, int> <>9__0_85;

				// Token: 0x040011DE RID: 4574
				public static Func<ControllerMap_Editor, int> <>9__0_86;

				// Token: 0x040011DF RID: 4575
				public static Func<ControllerMap_Editor, string> <>9__0_87;

				// Token: 0x040011E0 RID: 4576
				public static Func<ActionElementMap, IList<ActionElementMap>, int> <>9__0_95;

				// Token: 0x040011E1 RID: 4577
				public static Func<ControllerMap_Editor, int> <>9__0_96;

				// Token: 0x040011E2 RID: 4578
				public static Func<ControllerMap_Editor, string> <>9__0_97;

				// Token: 0x040011E3 RID: 4579
				public static Func<ActionElementMap, IList<ActionElementMap>, int> <>9__0_107;
			}

			// Token: 0x0200026D RID: 621
			[CompilerGenerated]
			private sealed class UxykCnTYhPQKQtADonaMrjWccMQq
			{
				// Token: 0x06001CC8 RID: 7368 RVA: 0x00087E18 File Offset: 0x00086018
				internal InputCategory YeIjdgaKCGAuIDMlwXlIDymBGwEUb(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputCategory> A_1)
				{
					InputCategory inputCategory = JsonTools.Clone<InputCategory>(A_1.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					InputCategory inputCategory2;
					if (A_1.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						inputCategory2 = A_1.MQceINxcWKRlzYfsUKwchvqcDbg;
					}
					else
					{
						this.InMEaNuwZgSdqrzxvikFDCYWEKXM.AddActionCategory();
						inputCategory2 = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					inputCategory.id = inputCategory2.id;
					int num = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(inputCategory2);
					A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = inputCategory;
					return inputCategory;
				}

				// Token: 0x06001CC9 RID: 7369 RVA: 0x00087E90 File Offset: 0x00086090
				internal InputBehavior BheaMlEDFmqNFBGKetSXhhOAeMHKB(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputBehavior> A_1)
				{
					InputBehavior inputBehavior = JsonTools.Clone<InputBehavior>(A_1.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					InputBehavior inputBehavior2;
					if (A_1.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						inputBehavior2 = A_1.MQceINxcWKRlzYfsUKwchvqcDbg;
					}
					else
					{
						this.InMEaNuwZgSdqrzxvikFDCYWEKXM.AddInputBehavior();
						inputBehavior2 = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					inputBehavior.id = inputBehavior2.id;
					int num = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(inputBehavior2);
					A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = inputBehavior;
					return inputBehavior;
				}

				// Token: 0x06001CCA RID: 7370 RVA: 0x00087F08 File Offset: 0x00086108
				internal InputAction QgcbxwbZoKaJJkYwXEmrIKXnhHiT(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputAction> A_1)
				{
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.KgLjGCdSAhCJffkTQIUTdtRfPMEec kgLjGCdSAhCJffkTQIUTdtRfPMEec = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.KgLjGCdSAhCJffkTQIUTdtRfPMEec();
					kgLjGCdSAhCJffkTQIUTdtRfPMEec.EGauJkFGvUbHaioaBsOkeDScpGCt = A_1;
					InputAction inputAction = JsonTools.Clone<InputAction>(kgLjGCdSAhCJffkTQIUTdtRfPMEec.EGauJkFGvUbHaioaBsOkeDScpGCt.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = this.DNfQKMaZoZSYsyasOhbNjysWkgvs.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(kgLjGCdSAhCJffkTQIUTdtRfPMEec.VbAbhvAUQDmabYyqjnrohEsLmrNCA));
					int num = ((boykxMiTARFhOPlSnWvIhmKkPYhc != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : 0);
					InputAction inputAction2;
					if (kgLjGCdSAhCJffkTQIUTdtRfPMEec.EGauJkFGvUbHaioaBsOkeDScpGCt.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						inputAction2 = kgLjGCdSAhCJffkTQIUTdtRfPMEec.EGauJkFGvUbHaioaBsOkeDScpGCt.MQceINxcWKRlzYfsUKwchvqcDbg;
					}
					else
					{
						this.InMEaNuwZgSdqrzxvikFDCYWEKXM.AddAction(num);
						inputAction2 = kgLjGCdSAhCJffkTQIUTdtRfPMEec.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[kgLjGCdSAhCJffkTQIUTdtRfPMEec.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					boykxMiTARFhOPlSnWvIhmKkPYhc = this.XgYgsMgpzykiakvzHiigjsRpFyDtA.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(kgLjGCdSAhCJffkTQIUTdtRfPMEec.SJnkRyTUwfJuLFDqeLyHRGpsdwBt));
					int num2 = ((boykxMiTARFhOPlSnWvIhmKkPYhc != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : 0);
					inputAction.id = inputAction2.id;
					if (num != inputAction2.categoryId)
					{
						this.InMEaNuwZgSdqrzxvikFDCYWEKXM.ChangeActionCategory(inputAction2.id, num);
					}
					inputAction.categoryId = num;
					inputAction.behaviorId = num2;
					int num3 = kgLjGCdSAhCJffkTQIUTdtRfPMEec.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(inputAction2);
					kgLjGCdSAhCJffkTQIUTdtRfPMEec.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[num3] = inputAction;
					return inputAction;
				}

				// Token: 0x06001CCB RID: 7371 RVA: 0x0008802C File Offset: 0x0008622C
				internal InputLayout InwVUIrhsfiMgUaktCagWbsbjbRG(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputLayout> A_1)
				{
					InputLayout inputLayout = JsonTools.Clone<InputLayout>(A_1.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					InputLayout inputLayout2;
					if (A_1.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						inputLayout2 = A_1.MQceINxcWKRlzYfsUKwchvqcDbg;
					}
					else
					{
						this.InMEaNuwZgSdqrzxvikFDCYWEKXM.AddKeyboardLayout();
						inputLayout2 = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					inputLayout.id = inputLayout2.id;
					int num = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(inputLayout2);
					A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = inputLayout;
					return inputLayout;
				}

				// Token: 0x06001CCC RID: 7372 RVA: 0x000880A4 File Offset: 0x000862A4
				internal InputLayout bGktTLOwRiwWOatEIkvQQnwIHodh(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputLayout> A_1)
				{
					InputLayout inputLayout = JsonTools.Clone<InputLayout>(A_1.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					InputLayout inputLayout2;
					if (A_1.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						inputLayout2 = A_1.MQceINxcWKRlzYfsUKwchvqcDbg;
					}
					else
					{
						this.InMEaNuwZgSdqrzxvikFDCYWEKXM.AddMouseLayout();
						inputLayout2 = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					inputLayout.id = inputLayout2.id;
					int num = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(inputLayout2);
					A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = inputLayout;
					return inputLayout;
				}

				// Token: 0x06001CCD RID: 7373 RVA: 0x0008811C File Offset: 0x0008631C
				internal InputLayout RMinjqUojHrOMyofgxnQnzFAhyhv(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputLayout> A_1)
				{
					InputLayout inputLayout = JsonTools.Clone<InputLayout>(A_1.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					InputLayout inputLayout2;
					if (A_1.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						inputLayout2 = A_1.MQceINxcWKRlzYfsUKwchvqcDbg;
					}
					else
					{
						this.InMEaNuwZgSdqrzxvikFDCYWEKXM.AddJoystickLayout();
						inputLayout2 = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					inputLayout.id = inputLayout2.id;
					int num = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(inputLayout2);
					A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = inputLayout;
					return inputLayout;
				}

				// Token: 0x06001CCE RID: 7374 RVA: 0x00088194 File Offset: 0x00086394
				internal InputLayout IzSScHSpniOgcoLeUINorTmAIWww(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputLayout> A_1)
				{
					InputLayout inputLayout = JsonTools.Clone<InputLayout>(A_1.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					InputLayout inputLayout2;
					if (A_1.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						inputLayout2 = A_1.MQceINxcWKRlzYfsUKwchvqcDbg;
					}
					else
					{
						this.InMEaNuwZgSdqrzxvikFDCYWEKXM.AddCustomControllerLayout();
						inputLayout2 = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					inputLayout.id = inputLayout2.id;
					int num = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(inputLayout2);
					A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = inputLayout;
					return inputLayout;
				}

				// Token: 0x06001CCF RID: 7375 RVA: 0x00025141 File Offset: 0x00023341
				internal List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> iGEkKWCLtLZJJQQoWixMccphFDLJ(ControllerType A_1)
				{
					switch (A_1)
					{
					case ControllerType.Keyboard:
						return this.QJHltjeejFPMeRczmsvlqXgXincU;
					case ControllerType.Mouse:
						return this.WvqWlRDGoNXgqpqfKArHKIONOvGU;
					case ControllerType.Joystick:
						return this.eUPsAgynNJFVgHapdQzsTSZuHuqk;
					default:
						if (A_1 != ControllerType.Custom)
						{
							throw new NotImplementedException();
						}
						return this.dlCowjbAKXZIiANwlljaTrJtzEsq;
					}
				}

				// Token: 0x06001CD0 RID: 7376 RVA: 0x0008820C File Offset: 0x0008640C
				internal CustomController_Editor GBhhkIJPPajBrvNpGsfZTcVZYoYC(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<CustomController_Editor> A_1)
				{
					CustomController_Editor customController_Editor = JsonTools.Clone<CustomController_Editor>(A_1.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					CustomController_Editor customController_Editor2;
					if (A_1.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						customController_Editor2 = A_1.MQceINxcWKRlzYfsUKwchvqcDbg;
					}
					else
					{
						this.InMEaNuwZgSdqrzxvikFDCYWEKXM.AddCustomController();
						customController_Editor2 = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					customController_Editor.id = customController_Editor2.id;
					int num = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(customController_Editor2);
					A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = customController_Editor;
					return customController_Editor;
				}

				// Token: 0x06001CD1 RID: 7377 RVA: 0x00088284 File Offset: 0x00086484
				internal ControllerMapLayoutManager_RuleSet_Editor kYFOPeXFgNaBuKmhDknsCXtwVagm(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMapLayoutManager_RuleSet_Editor> A_1)
				{
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.DgLzZryjYaITmrqVMzNsZGgJURoB dgLzZryjYaITmrqVMzNsZGgJURoB = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.DgLzZryjYaITmrqVMzNsZGgJURoB();
					dgLzZryjYaITmrqVMzNsZGgJURoB.EGauJkFGvUbHaioaBsOkeDScpGCt = A_1;
					ControllerMapLayoutManager_RuleSet_Editor controllerMapLayoutManager_RuleSet_Editor = JsonTools.Clone<ControllerMapLayoutManager_RuleSet_Editor>(dgLzZryjYaITmrqVMzNsZGgJURoB.EGauJkFGvUbHaioaBsOkeDScpGCt.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					int num = ((controllerMapLayoutManager_RuleSet_Editor.rules != null) ? controllerMapLayoutManager_RuleSet_Editor.rules.Count : 0);
					for (int i = 0; i < num; i++)
					{
						ControllerMapLayoutManager_Rule_Editor controllerMapLayoutManager_Rule_Editor = controllerMapLayoutManager_RuleSet_Editor.rules[i];
						if (controllerMapLayoutManager_Rule_Editor != null && controllerMapLayoutManager_Rule_Editor.categoryIds != null)
						{
							List<int> list = new List<int>();
							int num2 = ((controllerMapLayoutManager_Rule_Editor.categoryIds != null) ? controllerMapLayoutManager_Rule_Editor.categoryIds.Count : 0);
							for (int j = 0; j < num2; j++)
							{
								UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.qgsFpeIPJeDuNXgLKfPBXITdARJVA qgsFpeIPJeDuNXgLKfPBXITdARJVA = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.qgsFpeIPJeDuNXgLKfPBXITdARJVA();
								qgsFpeIPJeDuNXgLKfPBXITdARJVA.kYlpBVhUIqzspgKLQCamPuGVigMc = dgLzZryjYaITmrqVMzNsZGgJURoB;
								qgsFpeIPJeDuNXgLKfPBXITdARJVA.ieTifBuzjpVJrAOdDkgFkBMilhwm = controllerMapLayoutManager_Rule_Editor.categoryIds[j];
								UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = this.iZnWTfxsGwCsjwvhLHMyfsKzIXoG.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(qgsFpeIPJeDuNXgLKfPBXITdARJVA.FiIfMriSCNgLYAKqfBjfINviCeite));
								if (boykxMiTARFhOPlSnWvIhmKkPYhc == null)
								{
									Logger.LogError("No new Map Category Id found for old id: " + qgsFpeIPJeDuNXgLKfPBXITdARJVA.ieTifBuzjpVJrAOdDkgFkBMilhwm.ToString());
								}
								else
								{
									list.Add(boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY);
								}
							}
							controllerMapLayoutManager_Rule_Editor.categoryIds = list;
						}
					}
					int num3 = ((controllerMapLayoutManager_RuleSet_Editor.rules != null) ? controllerMapLayoutManager_RuleSet_Editor.rules.Count : 0);
					for (int k = 0; k < num3; k++)
					{
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.GTqXemDZSmzWkTwZYtkVmmkrQeUA gtqXemDZSmzWkTwZYtkVmmkrQeUA = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.GTqXemDZSmzWkTwZYtkVmmkrQeUA();
						gtqXemDZSmzWkTwZYtkVmmkrQeUA.eOLsIobcuEvVvuPmkBQGaOlHxmnZ = dgLzZryjYaITmrqVMzNsZGgJURoB;
						ControllerMapLayoutManager_Rule_Editor controllerMapLayoutManager_Rule_Editor2 = controllerMapLayoutManager_RuleSet_Editor.rules[k];
						if (controllerMapLayoutManager_Rule_Editor2 != null && controllerMapLayoutManager_Rule_Editor2.layoutId > 0)
						{
							ControllerType controllerType = controllerMapLayoutManager_Rule_Editor2.controllerSetSelector.controllerType;
							List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> list2 = this.hTkApTwGLBOBEVUcVurxwFQPxScw.Invoke(controllerType);
							gtqXemDZSmzWkTwZYtkVmmkrQeUA.ieTifBuzjpVJrAOdDkgFkBMilhwm = controllerMapLayoutManager_Rule_Editor2.layoutId;
							UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc2 = list2.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(gtqXemDZSmzWkTwZYtkVmmkrQeUA.EcpciumAwxINpgeaRJFYQaDYDruAA));
							if (boykxMiTARFhOPlSnWvIhmKkPYhc2 == null)
							{
								controllerMapLayoutManager_Rule_Editor2.layoutId = -1;
								Logger.LogError("No new " + controllerType.ToString() + " Layout Id found for old id: " + gtqXemDZSmzWkTwZYtkVmmkrQeUA.ieTifBuzjpVJrAOdDkgFkBMilhwm.ToString());
							}
							else
							{
								controllerMapLayoutManager_Rule_Editor2.layoutId = boykxMiTARFhOPlSnWvIhmKkPYhc2.IxFGvVXiWlqBgJqhkbJdpGUKEOwY;
							}
						}
					}
					int num4 = ((controllerMapLayoutManager_RuleSet_Editor.rules != null) ? controllerMapLayoutManager_RuleSet_Editor.rules.Count : 0);
					for (int l = 0; l < num4; l++)
					{
						ControllerMapLayoutManager_Rule_Editor controllerMapLayoutManager_Rule_Editor3 = controllerMapLayoutManager_RuleSet_Editor.rules[l];
						if (controllerMapLayoutManager_Rule_Editor3 != null && controllerMapLayoutManager_Rule_Editor3.controllerSetSelector != null && controllerMapLayoutManager_Rule_Editor3.controllerSetSelector.controllerType == ControllerType.Custom)
						{
							UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.XWXIABUfZILufpWNIThGkFYyYDRo xwxiabufZILufpWNIThGkFYyYDRo = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.XWXIABUfZILufpWNIThGkFYyYDRo();
							xwxiabufZILufpWNIThGkFYyYDRo.ZciQTmMZJvShvmmcrxLuZBPWvndt = dgLzZryjYaITmrqVMzNsZGgJURoB;
							List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> ljtyFQMLOATospRUFXkpNMCpvjgF = this.LJTyFQMLOATospRUFXkpNMCpvjgF;
							xwxiabufZILufpWNIThGkFYyYDRo.ieTifBuzjpVJrAOdDkgFkBMilhwm = controllerMapLayoutManager_Rule_Editor3.controllerSetSelector.customControllerSourceId;
							UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc3 = ljtyFQMLOATospRUFXkpNMCpvjgF.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(xwxiabufZILufpWNIThGkFYyYDRo.bNWBcfVLIhdAgamtMZWGqzjENldv));
							if (boykxMiTARFhOPlSnWvIhmKkPYhc3 == null)
							{
								controllerMapLayoutManager_Rule_Editor3.controllerSetSelector.customControllerSourceId = -1;
								Logger.LogError("No new Custom Controller found for old id: " + xwxiabufZILufpWNIThGkFYyYDRo.ieTifBuzjpVJrAOdDkgFkBMilhwm.ToString());
							}
							else
							{
								controllerMapLayoutManager_Rule_Editor3.controllerSetSelector.customControllerSourceId = boykxMiTARFhOPlSnWvIhmKkPYhc3.IxFGvVXiWlqBgJqhkbJdpGUKEOwY;
							}
						}
					}
					ControllerMapLayoutManager_RuleSet_Editor controllerMapLayoutManager_RuleSet_Editor2;
					if (dgLzZryjYaITmrqVMzNsZGgJURoB.EGauJkFGvUbHaioaBsOkeDScpGCt.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						controllerMapLayoutManager_RuleSet_Editor2 = dgLzZryjYaITmrqVMzNsZGgJURoB.EGauJkFGvUbHaioaBsOkeDScpGCt.MQceINxcWKRlzYfsUKwchvqcDbg;
					}
					else
					{
						this.InMEaNuwZgSdqrzxvikFDCYWEKXM.AddControllerMapLayoutManagerRuleSet();
						controllerMapLayoutManager_RuleSet_Editor2 = dgLzZryjYaITmrqVMzNsZGgJURoB.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[dgLzZryjYaITmrqVMzNsZGgJURoB.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					controllerMapLayoutManager_RuleSet_Editor.id = controllerMapLayoutManager_RuleSet_Editor2.id;
					int num5 = dgLzZryjYaITmrqVMzNsZGgJURoB.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(controllerMapLayoutManager_RuleSet_Editor2);
					dgLzZryjYaITmrqVMzNsZGgJURoB.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[num5] = controllerMapLayoutManager_RuleSet_Editor;
					return controllerMapLayoutManager_RuleSet_Editor;
				}

				// Token: 0x06001CD2 RID: 7378 RVA: 0x000885E8 File Offset: 0x000867E8
				internal ControllerMapEnabler_RuleSet_Editor CWKbVLrCSyXUJjMylViMoOxJbdvf(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMapEnabler_RuleSet_Editor> A_1)
				{
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.HOpjwvTUMVfUPMynRpRwncUNewQq hopjwvTUMVfUPMynRpRwncUNewQq = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.HOpjwvTUMVfUPMynRpRwncUNewQq();
					hopjwvTUMVfUPMynRpRwncUNewQq.EGauJkFGvUbHaioaBsOkeDScpGCt = A_1;
					ControllerMapEnabler_RuleSet_Editor controllerMapEnabler_RuleSet_Editor = JsonTools.Clone<ControllerMapEnabler_RuleSet_Editor>(hopjwvTUMVfUPMynRpRwncUNewQq.EGauJkFGvUbHaioaBsOkeDScpGCt.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					int num = ((controllerMapEnabler_RuleSet_Editor.rules != null) ? controllerMapEnabler_RuleSet_Editor.rules.Count : 0);
					for (int i = 0; i < num; i++)
					{
						ControllerMapEnabler_Rule_Editor controllerMapEnabler_Rule_Editor = controllerMapEnabler_RuleSet_Editor.rules[i];
						if (controllerMapEnabler_Rule_Editor != null && controllerMapEnabler_Rule_Editor.categoryIds != null)
						{
							List<int> list = new List<int>();
							for (int j = 0; j < controllerMapEnabler_Rule_Editor.categoryIds.Count; j++)
							{
								UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.iEblvGtCVEHqgBiuQrfBNXHUthnn iEblvGtCVEHqgBiuQrfBNXHUthnn = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.iEblvGtCVEHqgBiuQrfBNXHUthnn();
								iEblvGtCVEHqgBiuQrfBNXHUthnn.PFawQrudYafyXffeHmcMYSnLyGvj = hopjwvTUMVfUPMynRpRwncUNewQq;
								iEblvGtCVEHqgBiuQrfBNXHUthnn.ieTifBuzjpVJrAOdDkgFkBMilhwm = controllerMapEnabler_Rule_Editor.categoryIds[j];
								UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = this.iZnWTfxsGwCsjwvhLHMyfsKzIXoG.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(iEblvGtCVEHqgBiuQrfBNXHUthnn.LcIrnqMxDtKhVrJsvrdpKfzWBtEiA));
								if (boykxMiTARFhOPlSnWvIhmKkPYhc == null)
								{
									Logger.LogError("No new Map Category Id found for old id: " + iEblvGtCVEHqgBiuQrfBNXHUthnn.ieTifBuzjpVJrAOdDkgFkBMilhwm.ToString());
								}
								else
								{
									list.Add(boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY);
								}
							}
							controllerMapEnabler_Rule_Editor.categoryIds = list;
						}
					}
					int num2 = ((controllerMapEnabler_RuleSet_Editor.rules != null) ? controllerMapEnabler_RuleSet_Editor.rules.Count : 0);
					for (int k = 0; k < num2; k++)
					{
						ControllerMapEnabler_Rule_Editor controllerMapEnabler_Rule_Editor2 = controllerMapEnabler_RuleSet_Editor.rules[k];
						if (controllerMapEnabler_Rule_Editor2 != null && controllerMapEnabler_Rule_Editor2.layoutIds != null)
						{
							ControllerType controllerType = controllerMapEnabler_Rule_Editor2.controllerSetSelector.controllerType;
							List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> list2 = this.hTkApTwGLBOBEVUcVurxwFQPxScw.Invoke(controllerType);
							List<int> list3 = new List<int>();
							int num3 = ((controllerMapEnabler_Rule_Editor2.layoutIds != null) ? controllerMapEnabler_Rule_Editor2.layoutIds.Count : 0);
							for (int l = 0; l < num3; l++)
							{
								UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.KGozhHsSbGiVcPWQBhjXmKkLulgv kgozhHsSbGiVcPWQBhjXmKkLulgv = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.KGozhHsSbGiVcPWQBhjXmKkLulgv();
								kgozhHsSbGiVcPWQBhjXmKkLulgv.rEGQuaXRHOGbXTecogRCJSBPYnsw = hopjwvTUMVfUPMynRpRwncUNewQq;
								kgozhHsSbGiVcPWQBhjXmKkLulgv.ieTifBuzjpVJrAOdDkgFkBMilhwm = controllerMapEnabler_Rule_Editor2.layoutIds[l];
								UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc2 = list2.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(kgozhHsSbGiVcPWQBhjXmKkLulgv.QWRgENRGawMRwPfZtBjBgKhOEtJQA));
								if (boykxMiTARFhOPlSnWvIhmKkPYhc2 == null)
								{
									Logger.LogError("No new " + controllerType.ToString() + " Layout Id found for old id: " + kgozhHsSbGiVcPWQBhjXmKkLulgv.ieTifBuzjpVJrAOdDkgFkBMilhwm.ToString());
								}
								else
								{
									list3.Add(boykxMiTARFhOPlSnWvIhmKkPYhc2.IxFGvVXiWlqBgJqhkbJdpGUKEOwY);
								}
							}
							controllerMapEnabler_Rule_Editor2.layoutIds = list3;
						}
					}
					int num4 = ((controllerMapEnabler_RuleSet_Editor.rules != null) ? controllerMapEnabler_RuleSet_Editor.rules.Count : 0);
					for (int m = 0; m < num4; m++)
					{
						ControllerMapEnabler_Rule_Editor controllerMapEnabler_Rule_Editor3 = controllerMapEnabler_RuleSet_Editor.rules[m];
						if (controllerMapEnabler_Rule_Editor3 != null && controllerMapEnabler_Rule_Editor3.controllerSetSelector != null && controllerMapEnabler_Rule_Editor3.controllerSetSelector.controllerType == ControllerType.Custom)
						{
							UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.awraDgHMzHUmSgsaqKxacoAkLlCz awraDgHMzHUmSgsaqKxacoAkLlCz = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.awraDgHMzHUmSgsaqKxacoAkLlCz();
							awraDgHMzHUmSgsaqKxacoAkLlCz.ecoBClHAFjrjNnPJjOEqacJBUgiO = hopjwvTUMVfUPMynRpRwncUNewQq;
							List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> ljtyFQMLOATospRUFXkpNMCpvjgF = this.LJTyFQMLOATospRUFXkpNMCpvjgF;
							awraDgHMzHUmSgsaqKxacoAkLlCz.ieTifBuzjpVJrAOdDkgFkBMilhwm = controllerMapEnabler_Rule_Editor3.controllerSetSelector.customControllerSourceId;
							UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc3 = ljtyFQMLOATospRUFXkpNMCpvjgF.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(awraDgHMzHUmSgsaqKxacoAkLlCz.sHwYFpNqPdatHIQyifLXUaAbjQBD));
							if (boykxMiTARFhOPlSnWvIhmKkPYhc3 == null)
							{
								controllerMapEnabler_Rule_Editor3.controllerSetSelector.customControllerSourceId = -1;
								Logger.LogError("No new Custom Controller found for old id: " + awraDgHMzHUmSgsaqKxacoAkLlCz.ieTifBuzjpVJrAOdDkgFkBMilhwm.ToString());
							}
							else
							{
								controllerMapEnabler_Rule_Editor3.controllerSetSelector.customControllerSourceId = boykxMiTARFhOPlSnWvIhmKkPYhc3.IxFGvVXiWlqBgJqhkbJdpGUKEOwY;
							}
						}
					}
					ControllerMapEnabler_RuleSet_Editor controllerMapEnabler_RuleSet_Editor2;
					if (hopjwvTUMVfUPMynRpRwncUNewQq.EGauJkFGvUbHaioaBsOkeDScpGCt.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						controllerMapEnabler_RuleSet_Editor2 = hopjwvTUMVfUPMynRpRwncUNewQq.EGauJkFGvUbHaioaBsOkeDScpGCt.MQceINxcWKRlzYfsUKwchvqcDbg;
					}
					else
					{
						this.InMEaNuwZgSdqrzxvikFDCYWEKXM.AddControllerMapEnablerRuleSet();
						controllerMapEnabler_RuleSet_Editor2 = hopjwvTUMVfUPMynRpRwncUNewQq.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[hopjwvTUMVfUPMynRpRwncUNewQq.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					controllerMapEnabler_RuleSet_Editor.id = controllerMapEnabler_RuleSet_Editor2.id;
					int num5 = hopjwvTUMVfUPMynRpRwncUNewQq.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(controllerMapEnabler_RuleSet_Editor2);
					hopjwvTUMVfUPMynRpRwncUNewQq.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[num5] = controllerMapEnabler_RuleSet_Editor;
					return controllerMapEnabler_RuleSet_Editor;
				}

				// Token: 0x06001CD3 RID: 7379 RVA: 0x00088984 File Offset: 0x00086B84
				internal Player_Editor wMyEZVUlznPrtNdUoLJRIyOMPvGP(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<Player_Editor> A_1)
				{
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.pvmoNmFQqGGYcVQWIGRnlrTrMSHA pvmoNmFQqGGYcVQWIGRnlrTrMSHA = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.pvmoNmFQqGGYcVQWIGRnlrTrMSHA();
					pvmoNmFQqGGYcVQWIGRnlrTrMSHA.xzoxfZcFcGKmcqQGWWZhrCFeOQpp = this;
					pvmoNmFQqGGYcVQWIGRnlrTrMSHA.EGauJkFGvUbHaioaBsOkeDScpGCt = A_1;
					Player_Editor player_Editor = JsonTools.Clone<Player_Editor>(pvmoNmFQqGGYcVQWIGRnlrTrMSHA.EGauJkFGvUbHaioaBsOkeDScpGCt.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					Action<List<Player_Editor.Mapping>, List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>> action = new Action<List<Player_Editor.Mapping>, List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>>(pvmoNmFQqGGYcVQWIGRnlrTrMSHA.OmPclzUgndjaDkMJQleZhiWeAGgOc);
					action.Invoke(player_Editor.defaultKeyboardMaps, this.QJHltjeejFPMeRczmsvlqXgXincU);
					action.Invoke(player_Editor.defaultMouseMaps, this.WvqWlRDGoNXgqpqfKArHKIONOvGU);
					action.Invoke(player_Editor.defaultJoystickMaps, this.eUPsAgynNJFVgHapdQzsTSZuHuqk);
					action.Invoke(player_Editor.defaultCustomControllerMaps, this.dlCowjbAKXZIiANwlljaTrJtzEsq);
					for (int i = 0; i < player_Editor.startingCustomControllers.Count; i++)
					{
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cRciSMznjAGoUaGMTpnDoIPjWTmHA cRciSMznjAGoUaGMTpnDoIPjWTmHA = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.cRciSMznjAGoUaGMTpnDoIPjWTmHA();
						cRciSMznjAGoUaGMTpnDoIPjWTmHA.FcVMLGWJAUqPJtMBCMBKlPBhKtbY = pvmoNmFQqGGYcVQWIGRnlrTrMSHA;
						cRciSMznjAGoUaGMTpnDoIPjWTmHA.kFaJtewDLCJYYRDHDjcLhlJMMduLA = player_Editor.startingCustomControllers[i];
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = this.LJTyFQMLOATospRUFXkpNMCpvjgF.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(cRciSMznjAGoUaGMTpnDoIPjWTmHA.diLLQHjcVxNnBhZKUgjOBkkifVvR));
						cRciSMznjAGoUaGMTpnDoIPjWTmHA.kFaJtewDLCJYYRDHDjcLhlJMMduLA.sourceId = ((boykxMiTARFhOPlSnWvIhmKkPYhc != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
					}
					List<Player_Editor.RuleSetMapping> list = new List<Player_Editor.RuleSetMapping>();
					List<Player_Editor.RuleSetMapping> ruleSets = player_Editor.controllerMapLayoutManagerSettings.ruleSets;
					for (int j = 0; j < ruleSets.Count; j++)
					{
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.iDJPZfrbGrgpgcqPQvXiFRWbNTPTA iDJPZfrbGrgpgcqPQvXiFRWbNTPTA = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.iDJPZfrbGrgpgcqPQvXiFRWbNTPTA();
						iDJPZfrbGrgpgcqPQvXiFRWbNTPTA.ooKpKdsPlEjDTzjgCpGWcjNghgCBA = pvmoNmFQqGGYcVQWIGRnlrTrMSHA;
						Player_Editor.RuleSetMapping ruleSetMapping = ruleSets[j];
						if (ruleSetMapping != null)
						{
							iDJPZfrbGrgpgcqPQvXiFRWbNTPTA.NHvzsbMPCSvpkuzvqSnibRBvdYiN = ruleSetMapping.id;
							UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc2 = this.MVdlPIqkZQRxNjxhoUBgkePKnywi.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(iDJPZfrbGrgpgcqPQvXiFRWbNTPTA.vzBKRERmrrrxvUbNrHqOJIqmaDMn));
							if (boykxMiTARFhOPlSnWvIhmKkPYhc2 == null)
							{
								Logger.LogError("No new Controller Map Layout Manager Set found for old id: " + iDJPZfrbGrgpgcqPQvXiFRWbNTPTA.NHvzsbMPCSvpkuzvqSnibRBvdYiN.ToString());
							}
							else
							{
								ruleSetMapping = ruleSetMapping.Clone();
								ruleSetMapping.id = boykxMiTARFhOPlSnWvIhmKkPYhc2.IxFGvVXiWlqBgJqhkbJdpGUKEOwY;
								list.Add(ruleSetMapping);
							}
						}
					}
					player_Editor.controllerMapLayoutManagerSettings.ruleSets = list;
					List<Player_Editor.RuleSetMapping> list2 = new List<Player_Editor.RuleSetMapping>();
					List<Player_Editor.RuleSetMapping> ruleSets2 = player_Editor.controllerMapEnablerSettings.ruleSets;
					for (int k = 0; k < ruleSets2.Count; k++)
					{
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.JkZVpeRmVyZlCSHGRIajemfRujiL jkZVpeRmVyZlCSHGRIajemfRujiL = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.JkZVpeRmVyZlCSHGRIajemfRujiL();
						jkZVpeRmVyZlCSHGRIajemfRujiL.JuaLkTAnHjbkwvQeUfPRIcraENoIA = pvmoNmFQqGGYcVQWIGRnlrTrMSHA;
						Player_Editor.RuleSetMapping ruleSetMapping2 = ruleSets2[k];
						if (ruleSetMapping2 != null)
						{
							jkZVpeRmVyZlCSHGRIajemfRujiL.NHvzsbMPCSvpkuzvqSnibRBvdYiN = ruleSetMapping2.id;
							UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc3 = this.JKJhTDefLyykopFCkVpthEjQjjmW.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(jkZVpeRmVyZlCSHGRIajemfRujiL.PDLWFjzsRWcnpfBqvWLOIfRNSszQ));
							if (boykxMiTARFhOPlSnWvIhmKkPYhc3 == null)
							{
								Logger.LogError("No new Controller Map Enabler Set found for old id: " + jkZVpeRmVyZlCSHGRIajemfRujiL.NHvzsbMPCSvpkuzvqSnibRBvdYiN.ToString());
							}
							else
							{
								ruleSetMapping2 = ruleSetMapping2.Clone();
								ruleSetMapping2.id = boykxMiTARFhOPlSnWvIhmKkPYhc3.IxFGvVXiWlqBgJqhkbJdpGUKEOwY;
								list2.Add(ruleSetMapping2);
							}
						}
					}
					player_Editor.controllerMapEnablerSettings.ruleSets = list2;
					Player_Editor player_Editor2;
					if (pvmoNmFQqGGYcVQWIGRnlrTrMSHA.EGauJkFGvUbHaioaBsOkeDScpGCt.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						player_Editor2 = pvmoNmFQqGGYcVQWIGRnlrTrMSHA.EGauJkFGvUbHaioaBsOkeDScpGCt.MQceINxcWKRlzYfsUKwchvqcDbg;
						Player_Editor player_Editor3 = JsonTools.Clone<Player_Editor>(player_Editor);
						player_Editor3.defaultKeyboardMaps.Clear();
						player_Editor3.defaultMouseMaps.Clear();
						player_Editor3.defaultJoystickMaps.Clear();
						player_Editor3.defaultCustomControllerMaps.Clear();
						player_Editor3.startingCustomControllers.Clear();
						Func<Player_Editor.Mapping, IList<Player_Editor.Mapping>, int> func = new Func<Player_Editor.Mapping, IList<Player_Editor.Mapping>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.DzWJHIEIpFajvPLpTonnZNIJexln);
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxwczXrIKxghMNDkeaBcEusJmzeEA<Player_Editor.Mapping>(player_Editor2.defaultKeyboardMaps, player_Editor.defaultKeyboardMaps, player_Editor3.defaultKeyboardMaps, func);
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxwczXrIKxghMNDkeaBcEusJmzeEA<Player_Editor.Mapping>(player_Editor2.defaultMouseMaps, player_Editor.defaultMouseMaps, player_Editor3.defaultMouseMaps, func);
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxwczXrIKxghMNDkeaBcEusJmzeEA<Player_Editor.Mapping>(player_Editor2.defaultJoystickMaps, player_Editor.defaultJoystickMaps, player_Editor3.defaultJoystickMaps, func);
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxwczXrIKxghMNDkeaBcEusJmzeEA<Player_Editor.Mapping>(player_Editor2.defaultCustomControllerMaps, player_Editor.defaultCustomControllerMaps, player_Editor3.defaultCustomControllerMaps, func);
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxwczXrIKxghMNDkeaBcEusJmzeEA<Player_Editor.CreateControllerInfo>(player_Editor2.startingCustomControllers, player_Editor.startingCustomControllers, player_Editor3.startingCustomControllers, new Func<Player_Editor.CreateControllerInfo, IList<Player_Editor.CreateControllerInfo>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.rBIkKXgmAkEuVQiPYGJfNccBilom));
						player_Editor = player_Editor3;
					}
					else
					{
						this.InMEaNuwZgSdqrzxvikFDCYWEKXM.AddPlayer();
						player_Editor2 = pvmoNmFQqGGYcVQWIGRnlrTrMSHA.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[pvmoNmFQqGGYcVQWIGRnlrTrMSHA.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					player_Editor.id = player_Editor2.id;
					int num = pvmoNmFQqGGYcVQWIGRnlrTrMSHA.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(player_Editor2);
					pvmoNmFQqGGYcVQWIGRnlrTrMSHA.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = player_Editor;
					return player_Editor;
				}

				// Token: 0x040011E4 RID: 4580
				public UserData InMEaNuwZgSdqrzxvikFDCYWEKXM;

				// Token: 0x040011E5 RID: 4581
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> DNfQKMaZoZSYsyasOhbNjysWkgvs;

				// Token: 0x040011E6 RID: 4582
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> XgYgsMgpzykiakvzHiigjsRpFyDtA;

				// Token: 0x040011E7 RID: 4583
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> QJHltjeejFPMeRczmsvlqXgXincU;

				// Token: 0x040011E8 RID: 4584
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> WvqWlRDGoNXgqpqfKArHKIONOvGU;

				// Token: 0x040011E9 RID: 4585
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> eUPsAgynNJFVgHapdQzsTSZuHuqk;

				// Token: 0x040011EA RID: 4586
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> dlCowjbAKXZIiANwlljaTrJtzEsq;

				// Token: 0x040011EB RID: 4587
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> iZnWTfxsGwCsjwvhLHMyfsKzIXoG;

				// Token: 0x040011EC RID: 4588
				public Func<ControllerType, List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>> hTkApTwGLBOBEVUcVurxwFQPxScw;

				// Token: 0x040011ED RID: 4589
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> LJTyFQMLOATospRUFXkpNMCpvjgF;

				// Token: 0x040011EE RID: 4590
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> MVdlPIqkZQRxNjxhoUBgkePKnywi;

				// Token: 0x040011EF RID: 4591
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> JKJhTDefLyykopFCkVpthEjQjjmW;

				// Token: 0x040011F0 RID: 4592
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> TdtHqUrAaOPNFTidUtoYHxwbarXl;
			}

			// Token: 0x0200026E RID: 622
			[CompilerGenerated]
			private sealed class KgLjGCdSAhCJffkTQIUTdtRfPMEec
			{
				// Token: 0x06001CD5 RID: 7381 RVA: 0x0002517D File Offset: 0x0002337D
				internal bool VbAbhvAUQDmabYyqjnrohEsLmrNCA(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.EGauJkFGvUbHaioaBsOkeDScpGCt.RYNQfEXmdoBaUhBdwEDArUMkBuFf.categoryId;
				}

				// Token: 0x06001CD6 RID: 7382 RVA: 0x000251A2 File Offset: 0x000233A2
				internal bool SJnkRyTUwfJuLFDqeLyHRGpsdwBt(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.EGauJkFGvUbHaioaBsOkeDScpGCt.RYNQfEXmdoBaUhBdwEDArUMkBuFf.behaviorId;
				}

				// Token: 0x040011F1 RID: 4593
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputAction> EGauJkFGvUbHaioaBsOkeDScpGCt;
			}

			// Token: 0x0200026F RID: 623
			[CompilerGenerated]
			private sealed class KGozhHsSbGiVcPWQBhjXmKkLulgv
			{
				// Token: 0x06001CD8 RID: 7384 RVA: 0x000251C7 File Offset: 0x000233C7
				internal bool QWRgENRGawMRwPfZtBjBgKhOEtJQA(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.rEGQuaXRHOGbXTecogRCJSBPYnsw.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ieTifBuzjpVJrAOdDkgFkBMilhwm;
				}

				// Token: 0x040011F2 RID: 4594
				public int ieTifBuzjpVJrAOdDkgFkBMilhwm;

				// Token: 0x040011F3 RID: 4595
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.HOpjwvTUMVfUPMynRpRwncUNewQq rEGQuaXRHOGbXTecogRCJSBPYnsw;
			}

			// Token: 0x02000270 RID: 624
			[CompilerGenerated]
			private sealed class awraDgHMzHUmSgsaqKxacoAkLlCz
			{
				// Token: 0x06001CDA RID: 7386 RVA: 0x000251E7 File Offset: 0x000233E7
				internal bool sHwYFpNqPdatHIQyifLXUaAbjQBD(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.ecoBClHAFjrjNnPJjOEqacJBUgiO.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ieTifBuzjpVJrAOdDkgFkBMilhwm;
				}

				// Token: 0x040011F4 RID: 4596
				public int ieTifBuzjpVJrAOdDkgFkBMilhwm;

				// Token: 0x040011F5 RID: 4597
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.HOpjwvTUMVfUPMynRpRwncUNewQq ecoBClHAFjrjNnPJjOEqacJBUgiO;
			}

			// Token: 0x02000271 RID: 625
			[CompilerGenerated]
			private sealed class pvmoNmFQqGGYcVQWIGRnlrTrMSHA
			{
				// Token: 0x06001CDC RID: 7388 RVA: 0x00088D88 File Offset: 0x00086F88
				internal void OmPclzUgndjaDkMJQleZhiWeAGgOc(List<Player_Editor.Mapping> A_1, List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> A_2)
				{
					for (int i = 0; i < A_1.Count; i++)
					{
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.EyogrinJDAaRRPCpcjpIaoTemgzC eyogrinJDAaRRPCpcjpIaoTemgzC = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.EyogrinJDAaRRPCpcjpIaoTemgzC();
						eyogrinJDAaRRPCpcjpIaoTemgzC.DPrArDMYDeVGBdmDTJARIlkNkPwy = this;
						eyogrinJDAaRRPCpcjpIaoTemgzC.YtQXPMJdcPJvZSkRAHHWVtEwLQbo = A_1[i];
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = this.xzoxfZcFcGKmcqQGWWZhrCFeOQpp.iZnWTfxsGwCsjwvhLHMyfsKzIXoG.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(eyogrinJDAaRRPCpcjpIaoTemgzC.pomClRWKfewKwGSBWnlHBmNildsj));
						eyogrinJDAaRRPCpcjpIaoTemgzC.YtQXPMJdcPJvZSkRAHHWVtEwLQbo.categoryId = ((boykxMiTARFhOPlSnWvIhmKkPYhc != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
						boykxMiTARFhOPlSnWvIhmKkPYhc = A_2.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(eyogrinJDAaRRPCpcjpIaoTemgzC.QpiaLZeBhOzxYipHbsSzbTeFOuaq));
						eyogrinJDAaRRPCpcjpIaoTemgzC.YtQXPMJdcPJvZSkRAHHWVtEwLQbo.layoutId = ((boykxMiTARFhOPlSnWvIhmKkPYhc != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
					}
				}

				// Token: 0x040011F6 RID: 4598
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<Player_Editor> EGauJkFGvUbHaioaBsOkeDScpGCt;

				// Token: 0x040011F7 RID: 4599
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.UxykCnTYhPQKQtADonaMrjWccMQq xzoxfZcFcGKmcqQGWWZhrCFeOQpp;
			}

			// Token: 0x02000272 RID: 626
			[CompilerGenerated]
			private sealed class EyogrinJDAaRRPCpcjpIaoTemgzC
			{
				// Token: 0x06001CDE RID: 7390 RVA: 0x00025207 File Offset: 0x00023407
				internal bool pomClRWKfewKwGSBWnlHBmNildsj(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.DPrArDMYDeVGBdmDTJARIlkNkPwy.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.YtQXPMJdcPJvZSkRAHHWVtEwLQbo.categoryId;
				}

				// Token: 0x06001CDF RID: 7391 RVA: 0x0002522C File Offset: 0x0002342C
				internal bool QpiaLZeBhOzxYipHbsSzbTeFOuaq(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.DPrArDMYDeVGBdmDTJARIlkNkPwy.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.YtQXPMJdcPJvZSkRAHHWVtEwLQbo.layoutId;
				}

				// Token: 0x040011F8 RID: 4600
				public Player_Editor.Mapping YtQXPMJdcPJvZSkRAHHWVtEwLQbo;

				// Token: 0x040011F9 RID: 4601
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.pvmoNmFQqGGYcVQWIGRnlrTrMSHA DPrArDMYDeVGBdmDTJARIlkNkPwy;
			}

			// Token: 0x02000273 RID: 627
			[CompilerGenerated]
			private sealed class cRciSMznjAGoUaGMTpnDoIPjWTmHA
			{
				// Token: 0x06001CE1 RID: 7393 RVA: 0x00025251 File Offset: 0x00023451
				internal bool diLLQHjcVxNnBhZKUgjOBkkifVvR(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.FcVMLGWJAUqPJtMBCMBKlPBhKtbY.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.kFaJtewDLCJYYRDHDjcLhlJMMduLA.sourceId;
				}

				// Token: 0x040011FA RID: 4602
				public Player_Editor.CreateControllerInfo kFaJtewDLCJYYRDHDjcLhlJMMduLA;

				// Token: 0x040011FB RID: 4603
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.pvmoNmFQqGGYcVQWIGRnlrTrMSHA FcVMLGWJAUqPJtMBCMBKlPBhKtbY;
			}

			// Token: 0x02000274 RID: 628
			[CompilerGenerated]
			private sealed class iDJPZfrbGrgpgcqPQvXiFRWbNTPTA
			{
				// Token: 0x06001CE3 RID: 7395 RVA: 0x00025276 File Offset: 0x00023476
				internal bool vzBKRERmrrrxvUbNrHqOJIqmaDMn(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.ooKpKdsPlEjDTzjgCpGWcjNghgCBA.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.NHvzsbMPCSvpkuzvqSnibRBvdYiN;
				}

				// Token: 0x040011FC RID: 4604
				public int NHvzsbMPCSvpkuzvqSnibRBvdYiN;

				// Token: 0x040011FD RID: 4605
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.pvmoNmFQqGGYcVQWIGRnlrTrMSHA ooKpKdsPlEjDTzjgCpGWcjNghgCBA;
			}

			// Token: 0x02000275 RID: 629
			[CompilerGenerated]
			private sealed class JkZVpeRmVyZlCSHGRIajemfRujiL
			{
				// Token: 0x06001CE5 RID: 7397 RVA: 0x00025296 File Offset: 0x00023496
				internal bool PDLWFjzsRWcnpfBqvWLOIfRNSszQ(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.JuaLkTAnHjbkwvQeUfPRIcraENoIA.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.NHvzsbMPCSvpkuzvqSnibRBvdYiN;
				}

				// Token: 0x040011FE RID: 4606
				public int NHvzsbMPCSvpkuzvqSnibRBvdYiN;

				// Token: 0x040011FF RID: 4607
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.pvmoNmFQqGGYcVQWIGRnlrTrMSHA JuaLkTAnHjbkwvQeUfPRIcraENoIA;
			}

			// Token: 0x02000276 RID: 630
			[CompilerGenerated]
			private sealed class wpguJyezcdiJXXrSusbuYmimKooV
			{
				// Token: 0x06001CE7 RID: 7399 RVA: 0x00088E24 File Offset: 0x00087024
				internal int ycOBsfCGWPkQfYfScWfjeToLYOofA(ControllerMap_Editor A_1, IList<ControllerMap_Editor> A_2)
				{
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.rkcVwMJssNKAPRMZxqtEqiRADfFFA rkcVwMJssNKAPRMZxqtEqiRADfFFA = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.rkcVwMJssNKAPRMZxqtEqiRADfFFA();
					rkcVwMJssNKAPRMZxqtEqiRADfFFA.kFaJtewDLCJYYRDHDjcLhlJMMduLA = A_1;
					for (int i = 0; i < A_2.Count; i++)
					{
						List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> iZnWTfxsGwCsjwvhLHMyfsKzIXoG = this.BCLdQSkHNsEHRqECGdiIdaCIRhLM.iZnWTfxsGwCsjwvhLHMyfsKzIXoG;
						Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> predicate;
						if ((predicate = rkcVwMJssNKAPRMZxqtEqiRADfFFA.RuAQClHmSfPWpnGHrfLAtNDIPKHU) == null)
						{
							predicate = (rkcVwMJssNKAPRMZxqtEqiRADfFFA.RuAQClHmSfPWpnGHrfLAtNDIPKHU = new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(rkcVwMJssNKAPRMZxqtEqiRADfFFA.kqunBqPBSrcIYXJOSeJthCVBFhGn));
						}
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = iZnWTfxsGwCsjwvhLHMyfsKzIXoG.Find(predicate);
						List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> list = this.qaZtAyUTxSzqWHBpHjuCjBmMjAcY;
						Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> predicate2;
						if ((predicate2 = rkcVwMJssNKAPRMZxqtEqiRADfFFA.ZnDBBjlGWZefhJEWRniAEhReNxRbc) == null)
						{
							predicate2 = (rkcVwMJssNKAPRMZxqtEqiRADfFFA.ZnDBBjlGWZefhJEWRniAEhReNxRbc = new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(rkcVwMJssNKAPRMZxqtEqiRADfFFA.NRGPCQbbcAneunPPTyOgfRQgFkxr));
						}
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc2 = list.Find(predicate2);
						if (boykxMiTARFhOPlSnWvIhmKkPYhc != null && boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY == A_2[i].categoryId && boykxMiTARFhOPlSnWvIhmKkPYhc2 != null && boykxMiTARFhOPlSnWvIhmKkPYhc2.IxFGvVXiWlqBgJqhkbJdpGUKEOwY == A_2[i].layoutId)
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CE8 RID: 7400 RVA: 0x00088EE8 File Offset: 0x000870E8
				internal ControllerMap_Editor gzCydaOhmwRXlPdwMfUTfqRIDTxj(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMap_Editor> A_1)
				{
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.vWYKFfzdJohAOZAOJSfgjWtMsTHB vWYKFfzdJohAOZAOJSfgjWtMsTHB = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.vWYKFfzdJohAOZAOJSfgjWtMsTHB();
					vWYKFfzdJohAOZAOJSfgjWtMsTHB.EGauJkFGvUbHaioaBsOkeDScpGCt = A_1;
					vWYKFfzdJohAOZAOJSfgjWtMsTHB.ZDjFeRwAtyClwCpqyfcUUwifMlthA = JsonTools.Clone<ControllerMap_Editor>(vWYKFfzdJohAOZAOJSfgjWtMsTHB.EGauJkFGvUbHaioaBsOkeDScpGCt.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = this.BCLdQSkHNsEHRqECGdiIdaCIRhLM.iZnWTfxsGwCsjwvhLHMyfsKzIXoG.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(vWYKFfzdJohAOZAOJSfgjWtMsTHB.VdGrTyewnKJRcCRYjpHkabBMtDjQ));
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc2 = this.qaZtAyUTxSzqWHBpHjuCjBmMjAcY.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(vWYKFfzdJohAOZAOJSfgjWtMsTHB.xpuFIWClYdSGjhXKaVTPZPeMvvBn));
					vWYKFfzdJohAOZAOJSfgjWtMsTHB.ZDjFeRwAtyClwCpqyfcUUwifMlthA.categoryId = ((boykxMiTARFhOPlSnWvIhmKkPYhc != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
					vWYKFfzdJohAOZAOJSfgjWtMsTHB.ZDjFeRwAtyClwCpqyfcUUwifMlthA.layoutId = ((boykxMiTARFhOPlSnWvIhmKkPYhc2 != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc2.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
					for (int i = 0; i < vWYKFfzdJohAOZAOJSfgjWtMsTHB.ZDjFeRwAtyClwCpqyfcUUwifMlthA.actionElementMaps.Count; i++)
					{
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.bvhnTOrEQwWyPNzsOQsIZXYglgOv bvhnTOrEQwWyPNzsOQsIZXYglgOv = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.bvhnTOrEQwWyPNzsOQsIZXYglgOv();
						bvhnTOrEQwWyPNzsOQsIZXYglgOv.gigiPJvEGxtFbngKTRyXJjKYhnOF = vWYKFfzdJohAOZAOJSfgjWtMsTHB;
						bvhnTOrEQwWyPNzsOQsIZXYglgOv.YtQXPMJdcPJvZSkRAHHWVtEwLQbo = bvhnTOrEQwWyPNzsOQsIZXYglgOv.gigiPJvEGxtFbngKTRyXJjKYhnOF.ZDjFeRwAtyClwCpqyfcUUwifMlthA.actionElementMaps[i];
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc3 = this.BCLdQSkHNsEHRqECGdiIdaCIRhLM.TdtHqUrAaOPNFTidUtoYHxwbarXl.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(bvhnTOrEQwWyPNzsOQsIZXYglgOv.fBbwHnMeggTpzzfQqzVjjYGqfttr));
						bvhnTOrEQwWyPNzsOQsIZXYglgOv.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId = ((boykxMiTARFhOPlSnWvIhmKkPYhc3 != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc3.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
						bvhnTOrEQwWyPNzsOQsIZXYglgOv.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionCategoryId = ((this.BCLdQSkHNsEHRqECGdiIdaCIRhLM.InMEaNuwZgSdqrzxvikFDCYWEKXM.GetActionById(bvhnTOrEQwWyPNzsOQsIZXYglgOv.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId) != null) ? this.BCLdQSkHNsEHRqECGdiIdaCIRhLM.InMEaNuwZgSdqrzxvikFDCYWEKXM.GetActionById(bvhnTOrEQwWyPNzsOQsIZXYglgOv.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId).categoryId : 0);
					}
					ControllerMap_Editor controllerMap_Editor;
					if (vWYKFfzdJohAOZAOJSfgjWtMsTHB.EGauJkFGvUbHaioaBsOkeDScpGCt.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						controllerMap_Editor = vWYKFfzdJohAOZAOJSfgjWtMsTHB.EGauJkFGvUbHaioaBsOkeDScpGCt.MQceINxcWKRlzYfsUKwchvqcDbg;
						ControllerMap_Editor controllerMap_Editor2 = JsonTools.Clone<ControllerMap_Editor>(vWYKFfzdJohAOZAOJSfgjWtMsTHB.ZDjFeRwAtyClwCpqyfcUUwifMlthA);
						controllerMap_Editor2.actionElementMaps.Clear();
						Func<ActionElementMap, IList<ActionElementMap>, int> func = new Func<ActionElementMap, IList<ActionElementMap>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.FxjNthBsmoYdXskLjhpCOYAHLJDC);
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxwczXrIKxghMNDkeaBcEusJmzeEA<ActionElementMap>(controllerMap_Editor.actionElementMaps, vWYKFfzdJohAOZAOJSfgjWtMsTHB.ZDjFeRwAtyClwCpqyfcUUwifMlthA.actionElementMaps, controllerMap_Editor2.actionElementMaps, func);
						vWYKFfzdJohAOZAOJSfgjWtMsTHB.ZDjFeRwAtyClwCpqyfcUUwifMlthA = controllerMap_Editor2;
					}
					else
					{
						this.BCLdQSkHNsEHRqECGdiIdaCIRhLM.InMEaNuwZgSdqrzxvikFDCYWEKXM.CreateKeyboardMap(vWYKFfzdJohAOZAOJSfgjWtMsTHB.ZDjFeRwAtyClwCpqyfcUUwifMlthA.categoryId, vWYKFfzdJohAOZAOJSfgjWtMsTHB.ZDjFeRwAtyClwCpqyfcUUwifMlthA.layoutId);
						controllerMap_Editor = vWYKFfzdJohAOZAOJSfgjWtMsTHB.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[vWYKFfzdJohAOZAOJSfgjWtMsTHB.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					vWYKFfzdJohAOZAOJSfgjWtMsTHB.ZDjFeRwAtyClwCpqyfcUUwifMlthA.id = controllerMap_Editor.id;
					int num = vWYKFfzdJohAOZAOJSfgjWtMsTHB.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(controllerMap_Editor);
					vWYKFfzdJohAOZAOJSfgjWtMsTHB.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = vWYKFfzdJohAOZAOJSfgjWtMsTHB.ZDjFeRwAtyClwCpqyfcUUwifMlthA;
					return vWYKFfzdJohAOZAOJSfgjWtMsTHB.ZDjFeRwAtyClwCpqyfcUUwifMlthA;
				}

				// Token: 0x04001200 RID: 4608
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> qaZtAyUTxSzqWHBpHjuCjBmMjAcY;

				// Token: 0x04001201 RID: 4609
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.UxykCnTYhPQKQtADonaMrjWccMQq BCLdQSkHNsEHRqECGdiIdaCIRhLM;
			}

			// Token: 0x02000277 RID: 631
			[CompilerGenerated]
			private sealed class rkcVwMJssNKAPRMZxqtEqiRADfFFA
			{
				// Token: 0x06001CEA RID: 7402 RVA: 0x000252B6 File Offset: 0x000234B6
				internal bool kqunBqPBSrcIYXJOSeJthCVBFhGn(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.haAfkHMAxNrBfhyYtbIjadCzHKRgA == this.kFaJtewDLCJYYRDHDjcLhlJMMduLA.categoryId;
				}

				// Token: 0x06001CEB RID: 7403 RVA: 0x000252CB File Offset: 0x000234CB
				internal bool NRGPCQbbcAneunPPTyOgfRQgFkxr(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.haAfkHMAxNrBfhyYtbIjadCzHKRgA == this.kFaJtewDLCJYYRDHDjcLhlJMMduLA.layoutId;
				}

				// Token: 0x04001202 RID: 4610
				public ControllerMap_Editor kFaJtewDLCJYYRDHDjcLhlJMMduLA;

				// Token: 0x04001203 RID: 4611
				public Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> RuAQClHmSfPWpnGHrfLAtNDIPKHU;

				// Token: 0x04001204 RID: 4612
				public Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> ZnDBBjlGWZefhJEWRniAEhReNxRbc;
			}

			// Token: 0x02000278 RID: 632
			[CompilerGenerated]
			private sealed class vWYKFfzdJohAOZAOJSfgjWtMsTHB
			{
				// Token: 0x06001CED RID: 7405 RVA: 0x000252E0 File Offset: 0x000234E0
				internal bool VdGrTyewnKJRcCRYjpHkabBMtDjQ(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ZDjFeRwAtyClwCpqyfcUUwifMlthA.categoryId;
				}

				// Token: 0x06001CEE RID: 7406 RVA: 0x00025300 File Offset: 0x00023500
				internal bool xpuFIWClYdSGjhXKaVTPZPeMvvBn(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ZDjFeRwAtyClwCpqyfcUUwifMlthA.layoutId;
				}

				// Token: 0x04001205 RID: 4613
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMap_Editor> EGauJkFGvUbHaioaBsOkeDScpGCt;

				// Token: 0x04001206 RID: 4614
				public ControllerMap_Editor ZDjFeRwAtyClwCpqyfcUUwifMlthA;
			}

			// Token: 0x02000279 RID: 633
			[CompilerGenerated]
			private sealed class CSYvHbsuJrmrlufPQflpvQVRfdxq
			{
				// Token: 0x06001CF0 RID: 7408 RVA: 0x00089160 File Offset: 0x00087360
				internal InputMapCategory WTluXIgqnbuNJvkMJQxivmHQmdYx(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<InputMapCategory> A_1)
				{
					InputMapCategory inputMapCategory = JsonTools.Clone<InputMapCategory>(A_1.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					InputMapCategory inputMapCategory2;
					if (A_1.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						inputMapCategory2 = A_1.MQceINxcWKRlzYfsUKwchvqcDbg;
					}
					else
					{
						this.dBxIoZtmaqGfRkJwkZpJQzCuaWKCb.InMEaNuwZgSdqrzxvikFDCYWEKXM.AddMapCategory();
						inputMapCategory2 = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					int num = A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(inputMapCategory2);
					if (A_1.DeEYqqFcdUXTXhBjXPJJEkLONLes == UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc.hmoXDYFWpTSYoBONvMSvMdiKgMBm.otherId)
					{
						this.nDzGXKKtSOYezvdQRPftUdXzFxIc.Add(num);
					}
					inputMapCategory.id = inputMapCategory2.id;
					A_1.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = inputMapCategory;
					return inputMapCategory;
				}

				// Token: 0x04001207 RID: 4615
				public List<int> nDzGXKKtSOYezvdQRPftUdXzFxIc;

				// Token: 0x04001208 RID: 4616
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.UxykCnTYhPQKQtADonaMrjWccMQq dBxIoZtmaqGfRkJwkZpJQzCuaWKCb;
			}

			// Token: 0x0200027A RID: 634
			[CompilerGenerated]
			private sealed class bvhnTOrEQwWyPNzsOQsIZXYglgOv
			{
				// Token: 0x06001CF2 RID: 7410 RVA: 0x00025320 File Offset: 0x00023520
				internal bool fBbwHnMeggTpzzfQqzVjjYGqfttr(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.gigiPJvEGxtFbngKTRyXJjKYhnOF.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId;
				}

				// Token: 0x04001209 RID: 4617
				public ActionElementMap YtQXPMJdcPJvZSkRAHHWVtEwLQbo;

				// Token: 0x0400120A RID: 4618
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.vWYKFfzdJohAOZAOJSfgjWtMsTHB gigiPJvEGxtFbngKTRyXJjKYhnOF;
			}

			// Token: 0x0200027B RID: 635
			[CompilerGenerated]
			private sealed class HaXDheBSsSuMsrxDFKzOjtdxLgfhA
			{
				// Token: 0x06001CF4 RID: 7412 RVA: 0x000891F0 File Offset: 0x000873F0
				internal int JZtWxxJDIqGhRWbhAqZDfCjdkJDI(ControllerMap_Editor A_1, IList<ControllerMap_Editor> A_2)
				{
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.WXpgBwYeZdbaekEiChkFjjorzMjpA wxpgBwYeZdbaekEiChkFjjorzMjpA = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.WXpgBwYeZdbaekEiChkFjjorzMjpA();
					wxpgBwYeZdbaekEiChkFjjorzMjpA.kFaJtewDLCJYYRDHDjcLhlJMMduLA = A_1;
					for (int i = 0; i < A_2.Count; i++)
					{
						List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> iZnWTfxsGwCsjwvhLHMyfsKzIXoG = this.uYPNQVHIqRhiJmwBxhyMtbDDYfEN.iZnWTfxsGwCsjwvhLHMyfsKzIXoG;
						Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> predicate;
						if ((predicate = wxpgBwYeZdbaekEiChkFjjorzMjpA.AfgEySErCMFKBwnlWjsdniqsyxco) == null)
						{
							predicate = (wxpgBwYeZdbaekEiChkFjjorzMjpA.AfgEySErCMFKBwnlWjsdniqsyxco = new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(wxpgBwYeZdbaekEiChkFjjorzMjpA.dCinGcuFUYeNLFmZVxuOuRADRXcnA));
						}
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = iZnWTfxsGwCsjwvhLHMyfsKzIXoG.Find(predicate);
						List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> list = this.qaZtAyUTxSzqWHBpHjuCjBmMjAcY;
						Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> predicate2;
						if ((predicate2 = wxpgBwYeZdbaekEiChkFjjorzMjpA.iYNIswPyBoUEqinpnIcznnypAqIN) == null)
						{
							predicate2 = (wxpgBwYeZdbaekEiChkFjjorzMjpA.iYNIswPyBoUEqinpnIcznnypAqIN = new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(wxpgBwYeZdbaekEiChkFjjorzMjpA.HKLMCuMGmZjfJPiNJFCuDgkMopzjA));
						}
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc2 = list.Find(predicate2);
						if (boykxMiTARFhOPlSnWvIhmKkPYhc != null && boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY == A_2[i].categoryId && boykxMiTARFhOPlSnWvIhmKkPYhc2 != null && boykxMiTARFhOPlSnWvIhmKkPYhc2.IxFGvVXiWlqBgJqhkbJdpGUKEOwY == A_2[i].layoutId)
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001CF5 RID: 7413 RVA: 0x000892B4 File Offset: 0x000874B4
				internal ControllerMap_Editor LkeplQMafitJiyYzrGMktbTIcDSi(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMap_Editor> A_1)
				{
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.aSyguODpoXoFAPljkWXVMhiFrOytA aSyguODpoXoFAPljkWXVMhiFrOytA = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.aSyguODpoXoFAPljkWXVMhiFrOytA();
					aSyguODpoXoFAPljkWXVMhiFrOytA.EGauJkFGvUbHaioaBsOkeDScpGCt = A_1;
					aSyguODpoXoFAPljkWXVMhiFrOytA.ZDjFeRwAtyClwCpqyfcUUwifMlthA = JsonTools.Clone<ControllerMap_Editor>(aSyguODpoXoFAPljkWXVMhiFrOytA.EGauJkFGvUbHaioaBsOkeDScpGCt.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = this.uYPNQVHIqRhiJmwBxhyMtbDDYfEN.iZnWTfxsGwCsjwvhLHMyfsKzIXoG.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(aSyguODpoXoFAPljkWXVMhiFrOytA.jXVTlNUDRKMtmeGEWyZnhnNRuxlt));
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc2 = this.qaZtAyUTxSzqWHBpHjuCjBmMjAcY.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(aSyguODpoXoFAPljkWXVMhiFrOytA.fckEeSbRAdqdthyQDNnzWOyAdspXB));
					aSyguODpoXoFAPljkWXVMhiFrOytA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.categoryId = ((boykxMiTARFhOPlSnWvIhmKkPYhc != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
					aSyguODpoXoFAPljkWXVMhiFrOytA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.layoutId = ((boykxMiTARFhOPlSnWvIhmKkPYhc2 != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc2.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
					for (int i = 0; i < aSyguODpoXoFAPljkWXVMhiFrOytA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.actionElementMaps.Count; i++)
					{
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.gQkjHPVLErHxncjpKnsevVzKLRDxA gQkjHPVLErHxncjpKnsevVzKLRDxA = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.gQkjHPVLErHxncjpKnsevVzKLRDxA();
						gQkjHPVLErHxncjpKnsevVzKLRDxA.ACYFyaMwFsBcigZlpGfxGHPziiOmA = aSyguODpoXoFAPljkWXVMhiFrOytA;
						gQkjHPVLErHxncjpKnsevVzKLRDxA.YtQXPMJdcPJvZSkRAHHWVtEwLQbo = gQkjHPVLErHxncjpKnsevVzKLRDxA.ACYFyaMwFsBcigZlpGfxGHPziiOmA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.actionElementMaps[i];
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc3 = this.uYPNQVHIqRhiJmwBxhyMtbDDYfEN.TdtHqUrAaOPNFTidUtoYHxwbarXl.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(gQkjHPVLErHxncjpKnsevVzKLRDxA.khJgwgiCmoCuXQSzQycaFhrClqdn));
						gQkjHPVLErHxncjpKnsevVzKLRDxA.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId = ((boykxMiTARFhOPlSnWvIhmKkPYhc3 != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc3.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
						gQkjHPVLErHxncjpKnsevVzKLRDxA.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionCategoryId = ((this.uYPNQVHIqRhiJmwBxhyMtbDDYfEN.InMEaNuwZgSdqrzxvikFDCYWEKXM.GetActionById(gQkjHPVLErHxncjpKnsevVzKLRDxA.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId) != null) ? this.uYPNQVHIqRhiJmwBxhyMtbDDYfEN.InMEaNuwZgSdqrzxvikFDCYWEKXM.GetActionById(gQkjHPVLErHxncjpKnsevVzKLRDxA.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId).categoryId : 0);
					}
					ControllerMap_Editor controllerMap_Editor;
					if (aSyguODpoXoFAPljkWXVMhiFrOytA.EGauJkFGvUbHaioaBsOkeDScpGCt.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						controllerMap_Editor = aSyguODpoXoFAPljkWXVMhiFrOytA.EGauJkFGvUbHaioaBsOkeDScpGCt.MQceINxcWKRlzYfsUKwchvqcDbg;
						ControllerMap_Editor controllerMap_Editor2 = JsonTools.Clone<ControllerMap_Editor>(aSyguODpoXoFAPljkWXVMhiFrOytA.ZDjFeRwAtyClwCpqyfcUUwifMlthA);
						controllerMap_Editor2.actionElementMaps.Clear();
						Func<ActionElementMap, IList<ActionElementMap>, int> func = new Func<ActionElementMap, IList<ActionElementMap>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.gDPmFstyXoJljyxjmheNxNjFmdkr);
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxwczXrIKxghMNDkeaBcEusJmzeEA<ActionElementMap>(controllerMap_Editor.actionElementMaps, aSyguODpoXoFAPljkWXVMhiFrOytA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.actionElementMaps, controllerMap_Editor2.actionElementMaps, func);
						aSyguODpoXoFAPljkWXVMhiFrOytA.ZDjFeRwAtyClwCpqyfcUUwifMlthA = controllerMap_Editor2;
					}
					else
					{
						this.uYPNQVHIqRhiJmwBxhyMtbDDYfEN.InMEaNuwZgSdqrzxvikFDCYWEKXM.CreateMouseMap(aSyguODpoXoFAPljkWXVMhiFrOytA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.categoryId, aSyguODpoXoFAPljkWXVMhiFrOytA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.layoutId);
						controllerMap_Editor = aSyguODpoXoFAPljkWXVMhiFrOytA.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[aSyguODpoXoFAPljkWXVMhiFrOytA.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					aSyguODpoXoFAPljkWXVMhiFrOytA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.id = controllerMap_Editor.id;
					int num = aSyguODpoXoFAPljkWXVMhiFrOytA.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(controllerMap_Editor);
					aSyguODpoXoFAPljkWXVMhiFrOytA.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = aSyguODpoXoFAPljkWXVMhiFrOytA.ZDjFeRwAtyClwCpqyfcUUwifMlthA;
					return aSyguODpoXoFAPljkWXVMhiFrOytA.ZDjFeRwAtyClwCpqyfcUUwifMlthA;
				}

				// Token: 0x0400120B RID: 4619
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> qaZtAyUTxSzqWHBpHjuCjBmMjAcY;

				// Token: 0x0400120C RID: 4620
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.UxykCnTYhPQKQtADonaMrjWccMQq uYPNQVHIqRhiJmwBxhyMtbDDYfEN;
			}

			// Token: 0x0200027C RID: 636
			[CompilerGenerated]
			private sealed class WXpgBwYeZdbaekEiChkFjjorzMjpA
			{
				// Token: 0x06001CF7 RID: 7415 RVA: 0x00025345 File Offset: 0x00023545
				internal bool dCinGcuFUYeNLFmZVxuOuRADRXcnA(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.haAfkHMAxNrBfhyYtbIjadCzHKRgA == this.kFaJtewDLCJYYRDHDjcLhlJMMduLA.categoryId;
				}

				// Token: 0x06001CF8 RID: 7416 RVA: 0x0002535A File Offset: 0x0002355A
				internal bool HKLMCuMGmZjfJPiNJFCuDgkMopzjA(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.haAfkHMAxNrBfhyYtbIjadCzHKRgA == this.kFaJtewDLCJYYRDHDjcLhlJMMduLA.layoutId;
				}

				// Token: 0x0400120D RID: 4621
				public ControllerMap_Editor kFaJtewDLCJYYRDHDjcLhlJMMduLA;

				// Token: 0x0400120E RID: 4622
				public Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> AfgEySErCMFKBwnlWjsdniqsyxco;

				// Token: 0x0400120F RID: 4623
				public Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> iYNIswPyBoUEqinpnIcznnypAqIN;
			}

			// Token: 0x0200027D RID: 637
			[CompilerGenerated]
			private sealed class aSyguODpoXoFAPljkWXVMhiFrOytA
			{
				// Token: 0x06001CFA RID: 7418 RVA: 0x0002536F File Offset: 0x0002356F
				internal bool jXVTlNUDRKMtmeGEWyZnhnNRuxlt(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ZDjFeRwAtyClwCpqyfcUUwifMlthA.categoryId;
				}

				// Token: 0x06001CFB RID: 7419 RVA: 0x0002538F File Offset: 0x0002358F
				internal bool fckEeSbRAdqdthyQDNnzWOyAdspXB(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ZDjFeRwAtyClwCpqyfcUUwifMlthA.layoutId;
				}

				// Token: 0x04001210 RID: 4624
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMap_Editor> EGauJkFGvUbHaioaBsOkeDScpGCt;

				// Token: 0x04001211 RID: 4625
				public ControllerMap_Editor ZDjFeRwAtyClwCpqyfcUUwifMlthA;
			}

			// Token: 0x0200027E RID: 638
			[CompilerGenerated]
			private sealed class gQkjHPVLErHxncjpKnsevVzKLRDxA
			{
				// Token: 0x06001CFD RID: 7421 RVA: 0x000253AF File Offset: 0x000235AF
				internal bool khJgwgiCmoCuXQSzQycaFhrClqdn(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.ACYFyaMwFsBcigZlpGfxGHPziiOmA.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId;
				}

				// Token: 0x04001212 RID: 4626
				public ActionElementMap YtQXPMJdcPJvZSkRAHHWVtEwLQbo;

				// Token: 0x04001213 RID: 4627
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.aSyguODpoXoFAPljkWXVMhiFrOytA ACYFyaMwFsBcigZlpGfxGHPziiOmA;
			}

			// Token: 0x0200027F RID: 639
			[CompilerGenerated]
			private sealed class pmfEeaocKQXchkPrwPydhkSrWXzC
			{
				// Token: 0x06001CFF RID: 7423 RVA: 0x0008952C File Offset: 0x0008772C
				internal int rjldNsbAvZJQpJrwnheprALYxGFE(ControllerMap_Editor A_1, IList<ControllerMap_Editor> A_2)
				{
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.VvqSLRFlnctqtFdGttitIhylweMN vvqSLRFlnctqtFdGttitIhylweMN = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.VvqSLRFlnctqtFdGttitIhylweMN();
					vvqSLRFlnctqtFdGttitIhylweMN.kFaJtewDLCJYYRDHDjcLhlJMMduLA = A_1;
					for (int i = 0; i < A_2.Count; i++)
					{
						List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> iZnWTfxsGwCsjwvhLHMyfsKzIXoG = this.RjOeSENPpnrZkaadfVLCpVRJRsBn.iZnWTfxsGwCsjwvhLHMyfsKzIXoG;
						Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> predicate;
						if ((predicate = vvqSLRFlnctqtFdGttitIhylweMN.IoeOfSIRuOZeQryLNKCbOFpfBeVS) == null)
						{
							predicate = (vvqSLRFlnctqtFdGttitIhylweMN.IoeOfSIRuOZeQryLNKCbOFpfBeVS = new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(vvqSLRFlnctqtFdGttitIhylweMN.KAEvMMeCPlbxAgYgwPkkYuyZOzqu));
						}
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = iZnWTfxsGwCsjwvhLHMyfsKzIXoG.Find(predicate);
						List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> list = this.qaZtAyUTxSzqWHBpHjuCjBmMjAcY;
						Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> predicate2;
						if ((predicate2 = vvqSLRFlnctqtFdGttitIhylweMN.bRsGjtgCsNflZeAACrCFznqlQcnNb) == null)
						{
							predicate2 = (vvqSLRFlnctqtFdGttitIhylweMN.bRsGjtgCsNflZeAACrCFznqlQcnNb = new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(vvqSLRFlnctqtFdGttitIhylweMN.oKSgQiBKeRvJeyEhCdWvvsVWYLQn));
						}
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc2 = list.Find(predicate2);
						if (vvqSLRFlnctqtFdGttitIhylweMN.kFaJtewDLCJYYRDHDjcLhlJMMduLA.hardwareGuid == A_2[i].hardwareGuid && boykxMiTARFhOPlSnWvIhmKkPYhc != null && boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY == A_2[i].categoryId && boykxMiTARFhOPlSnWvIhmKkPYhc2 != null && boykxMiTARFhOPlSnWvIhmKkPYhc2.IxFGvVXiWlqBgJqhkbJdpGUKEOwY == A_2[i].layoutId)
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001D00 RID: 7424 RVA: 0x0008960C File Offset: 0x0008780C
				internal ControllerMap_Editor LelBwMRilYbYsLcccfxvnmlngWVm(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMap_Editor> A_1)
				{
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.rUEahOhmUtHvhZtKDuuwJXtRPwZV rUEahOhmUtHvhZtKDuuwJXtRPwZV = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.rUEahOhmUtHvhZtKDuuwJXtRPwZV();
					rUEahOhmUtHvhZtKDuuwJXtRPwZV.EGauJkFGvUbHaioaBsOkeDScpGCt = A_1;
					rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA = JsonTools.Clone<ControllerMap_Editor>(rUEahOhmUtHvhZtKDuuwJXtRPwZV.EGauJkFGvUbHaioaBsOkeDScpGCt.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = this.RjOeSENPpnrZkaadfVLCpVRJRsBn.iZnWTfxsGwCsjwvhLHMyfsKzIXoG.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(rUEahOhmUtHvhZtKDuuwJXtRPwZV.oipIjVIibRaMmSLOsCzagdQKfleZA));
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc2 = this.qaZtAyUTxSzqWHBpHjuCjBmMjAcY.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(rUEahOhmUtHvhZtKDuuwJXtRPwZV.djhzjdghgEfKArOTWnWWaNBpFdub));
					rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA.categoryId = ((boykxMiTARFhOPlSnWvIhmKkPYhc != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
					rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA.layoutId = ((boykxMiTARFhOPlSnWvIhmKkPYhc2 != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc2.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
					for (int i = 0; i < rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA.actionElementMaps.Count; i++)
					{
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.dHviQitXgEoQCGsJVSCYaOndXYGD dHviQitXgEoQCGsJVSCYaOndXYGD = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.dHviQitXgEoQCGsJVSCYaOndXYGD();
						dHviQitXgEoQCGsJVSCYaOndXYGD.hJOAsYChYEAHVDYOqLJQkoUMdPhdb = rUEahOhmUtHvhZtKDuuwJXtRPwZV;
						dHviQitXgEoQCGsJVSCYaOndXYGD.YtQXPMJdcPJvZSkRAHHWVtEwLQbo = dHviQitXgEoQCGsJVSCYaOndXYGD.hJOAsYChYEAHVDYOqLJQkoUMdPhdb.ZDjFeRwAtyClwCpqyfcUUwifMlthA.actionElementMaps[i];
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc3 = this.RjOeSENPpnrZkaadfVLCpVRJRsBn.TdtHqUrAaOPNFTidUtoYHxwbarXl.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(dHviQitXgEoQCGsJVSCYaOndXYGD.TEKjWcskgXPGBNmLNKqdigPGjYfk));
						dHviQitXgEoQCGsJVSCYaOndXYGD.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId = ((boykxMiTARFhOPlSnWvIhmKkPYhc3 != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc3.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
						dHviQitXgEoQCGsJVSCYaOndXYGD.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionCategoryId = ((this.RjOeSENPpnrZkaadfVLCpVRJRsBn.InMEaNuwZgSdqrzxvikFDCYWEKXM.GetActionById(dHviQitXgEoQCGsJVSCYaOndXYGD.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId) != null) ? this.RjOeSENPpnrZkaadfVLCpVRJRsBn.InMEaNuwZgSdqrzxvikFDCYWEKXM.GetActionById(dHviQitXgEoQCGsJVSCYaOndXYGD.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId).categoryId : 0);
					}
					ControllerMap_Editor controllerMap_Editor;
					if (rUEahOhmUtHvhZtKDuuwJXtRPwZV.EGauJkFGvUbHaioaBsOkeDScpGCt.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						controllerMap_Editor = rUEahOhmUtHvhZtKDuuwJXtRPwZV.EGauJkFGvUbHaioaBsOkeDScpGCt.MQceINxcWKRlzYfsUKwchvqcDbg;
						ControllerMap_Editor controllerMap_Editor2 = JsonTools.Clone<ControllerMap_Editor>(rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA);
						controllerMap_Editor2.actionElementMaps.Clear();
						Func<ActionElementMap, IList<ActionElementMap>, int> func = new Func<ActionElementMap, IList<ActionElementMap>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.TpbZLuvgPzDDmGTdsHAsQRwmlauI);
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxwczXrIKxghMNDkeaBcEusJmzeEA<ActionElementMap>(controllerMap_Editor.actionElementMaps, rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA.actionElementMaps, controllerMap_Editor2.actionElementMaps, func);
						rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA = controllerMap_Editor2;
					}
					else
					{
						this.RjOeSENPpnrZkaadfVLCpVRJRsBn.InMEaNuwZgSdqrzxvikFDCYWEKXM.CreateJoystickMap(rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA.categoryId, rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA.hardwareGuid, rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA.layoutId);
						controllerMap_Editor = rUEahOhmUtHvhZtKDuuwJXtRPwZV.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[rUEahOhmUtHvhZtKDuuwJXtRPwZV.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA.id = controllerMap_Editor.id;
					int num = rUEahOhmUtHvhZtKDuuwJXtRPwZV.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(controllerMap_Editor);
					rUEahOhmUtHvhZtKDuuwJXtRPwZV.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA;
					return rUEahOhmUtHvhZtKDuuwJXtRPwZV.ZDjFeRwAtyClwCpqyfcUUwifMlthA;
				}

				// Token: 0x04001214 RID: 4628
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> qaZtAyUTxSzqWHBpHjuCjBmMjAcY;

				// Token: 0x04001215 RID: 4629
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.UxykCnTYhPQKQtADonaMrjWccMQq RjOeSENPpnrZkaadfVLCpVRJRsBn;
			}

			// Token: 0x02000280 RID: 640
			[CompilerGenerated]
			private sealed class VvqSLRFlnctqtFdGttitIhylweMN
			{
				// Token: 0x06001D02 RID: 7426 RVA: 0x000253D4 File Offset: 0x000235D4
				internal bool KAEvMMeCPlbxAgYgwPkkYuyZOzqu(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.haAfkHMAxNrBfhyYtbIjadCzHKRgA == this.kFaJtewDLCJYYRDHDjcLhlJMMduLA.categoryId;
				}

				// Token: 0x06001D03 RID: 7427 RVA: 0x000253E9 File Offset: 0x000235E9
				internal bool oKSgQiBKeRvJeyEhCdWvvsVWYLQn(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.haAfkHMAxNrBfhyYtbIjadCzHKRgA == this.kFaJtewDLCJYYRDHDjcLhlJMMduLA.layoutId;
				}

				// Token: 0x04001216 RID: 4630
				public ControllerMap_Editor kFaJtewDLCJYYRDHDjcLhlJMMduLA;

				// Token: 0x04001217 RID: 4631
				public Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> IoeOfSIRuOZeQryLNKCbOFpfBeVS;

				// Token: 0x04001218 RID: 4632
				public Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> bRsGjtgCsNflZeAACrCFznqlQcnNb;
			}

			// Token: 0x02000281 RID: 641
			[CompilerGenerated]
			private sealed class rUEahOhmUtHvhZtKDuuwJXtRPwZV
			{
				// Token: 0x06001D05 RID: 7429 RVA: 0x000253FE File Offset: 0x000235FE
				internal bool oipIjVIibRaMmSLOsCzagdQKfleZA(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ZDjFeRwAtyClwCpqyfcUUwifMlthA.categoryId;
				}

				// Token: 0x06001D06 RID: 7430 RVA: 0x0002541E File Offset: 0x0002361E
				internal bool djhzjdghgEfKArOTWnWWaNBpFdub(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ZDjFeRwAtyClwCpqyfcUUwifMlthA.layoutId;
				}

				// Token: 0x04001219 RID: 4633
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMap_Editor> EGauJkFGvUbHaioaBsOkeDScpGCt;

				// Token: 0x0400121A RID: 4634
				public ControllerMap_Editor ZDjFeRwAtyClwCpqyfcUUwifMlthA;
			}

			// Token: 0x02000282 RID: 642
			[CompilerGenerated]
			private sealed class dHviQitXgEoQCGsJVSCYaOndXYGD
			{
				// Token: 0x06001D08 RID: 7432 RVA: 0x0002543E File Offset: 0x0002363E
				internal bool TEKjWcskgXPGBNmLNKqdigPGjYfk(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.hJOAsYChYEAHVDYOqLJQkoUMdPhdb.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId;
				}

				// Token: 0x0400121B RID: 4635
				public ActionElementMap YtQXPMJdcPJvZSkRAHHWVtEwLQbo;

				// Token: 0x0400121C RID: 4636
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.rUEahOhmUtHvhZtKDuuwJXtRPwZV hJOAsYChYEAHVDYOqLJQkoUMdPhdb;
			}

			// Token: 0x02000283 RID: 643
			[CompilerGenerated]
			private sealed class GnkQpMouBkdgYINDoZamzZXIarOb
			{
				// Token: 0x06001D0A RID: 7434 RVA: 0x0008988C File Offset: 0x00087A8C
				internal int kUYLsJpOAUFrzzugAutzUpppcPni(ControllerMap_Editor A_1, IList<ControllerMap_Editor> A_2)
				{
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.NVbrXpvgmENoMIWSgrqEpIdVqugi nvbrXpvgmENoMIWSgrqEpIdVqugi = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.NVbrXpvgmENoMIWSgrqEpIdVqugi();
					nvbrXpvgmENoMIWSgrqEpIdVqugi.kFaJtewDLCJYYRDHDjcLhlJMMduLA = A_1;
					for (int i = 0; i < A_2.Count; i++)
					{
						List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> ljtyFQMLOATospRUFXkpNMCpvjgF = this.RjOAaYpjByLHKeTDLsxFNrxYDYZn.LJTyFQMLOATospRUFXkpNMCpvjgF;
						Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> predicate;
						if ((predicate = nvbrXpvgmENoMIWSgrqEpIdVqugi.SXJeFCnRxVfbUBvvbVMMrvUiugMbA) == null)
						{
							predicate = (nvbrXpvgmENoMIWSgrqEpIdVqugi.SXJeFCnRxVfbUBvvbVMMrvUiugMbA = new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(nvbrXpvgmENoMIWSgrqEpIdVqugi.hnLfxUYPsugjtVEXexWWEvcHsUJe));
						}
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = ljtyFQMLOATospRUFXkpNMCpvjgF.Find(predicate);
						List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> iZnWTfxsGwCsjwvhLHMyfsKzIXoG = this.RjOAaYpjByLHKeTDLsxFNrxYDYZn.iZnWTfxsGwCsjwvhLHMyfsKzIXoG;
						Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> predicate2;
						if ((predicate2 = nvbrXpvgmENoMIWSgrqEpIdVqugi.atdcUeCwYiyPtfvztuNYhdqXPrvmA) == null)
						{
							predicate2 = (nvbrXpvgmENoMIWSgrqEpIdVqugi.atdcUeCwYiyPtfvztuNYhdqXPrvmA = new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(nvbrXpvgmENoMIWSgrqEpIdVqugi.jnUzBkbsuwixSpVFrblsbNpLTGys));
						}
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc2 = iZnWTfxsGwCsjwvhLHMyfsKzIXoG.Find(predicate2);
						List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> list = this.qaZtAyUTxSzqWHBpHjuCjBmMjAcY;
						Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> predicate3;
						if ((predicate3 = nvbrXpvgmENoMIWSgrqEpIdVqugi.gsOuTVIERkNXFmMMDgbOIxzoIYkv) == null)
						{
							predicate3 = (nvbrXpvgmENoMIWSgrqEpIdVqugi.gsOuTVIERkNXFmMMDgbOIxzoIYkv = new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(nvbrXpvgmENoMIWSgrqEpIdVqugi.GIQCbzcjZnbynIWNPvLQcUCgiyUDA));
						}
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc3 = list.Find(predicate3);
						if (boykxMiTARFhOPlSnWvIhmKkPYhc != null && boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY == A_2[i].customControllerUid && boykxMiTARFhOPlSnWvIhmKkPYhc2 != null && boykxMiTARFhOPlSnWvIhmKkPYhc2.IxFGvVXiWlqBgJqhkbJdpGUKEOwY == A_2[i].categoryId && boykxMiTARFhOPlSnWvIhmKkPYhc3 != null && boykxMiTARFhOPlSnWvIhmKkPYhc3.IxFGvVXiWlqBgJqhkbJdpGUKEOwY == A_2[i].layoutId)
						{
							return i;
						}
					}
					return -1;
				}

				// Token: 0x06001D0B RID: 7435 RVA: 0x0008999C File Offset: 0x00087B9C
				internal ControllerMap_Editor DzNovQEwRcNOEBLvCfFLSyIjqrcx(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMap_Editor> A_1)
				{
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.TQBNENIaVjCHOyNRlcHfEdqiHcnjA tqbneniaVjCHOyNRlcHfEdqiHcnjA = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.TQBNENIaVjCHOyNRlcHfEdqiHcnjA();
					tqbneniaVjCHOyNRlcHfEdqiHcnjA.EGauJkFGvUbHaioaBsOkeDScpGCt = A_1;
					tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA = JsonTools.Clone<ControllerMap_Editor>(tqbneniaVjCHOyNRlcHfEdqiHcnjA.EGauJkFGvUbHaioaBsOkeDScpGCt.RYNQfEXmdoBaUhBdwEDArUMkBuFf);
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc = this.RjOAaYpjByLHKeTDLsxFNrxYDYZn.LJTyFQMLOATospRUFXkpNMCpvjgF.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(tqbneniaVjCHOyNRlcHfEdqiHcnjA.HyhxAWKlQAPRUGWAwBgUjqBlAIVBA));
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc2 = this.RjOAaYpjByLHKeTDLsxFNrxYDYZn.iZnWTfxsGwCsjwvhLHMyfsKzIXoG.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(tqbneniaVjCHOyNRlcHfEdqiHcnjA.jDEgAWcXiNenHOdJHpVTEoDXyZsG));
					UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc3 = this.qaZtAyUTxSzqWHBpHjuCjBmMjAcY.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(tqbneniaVjCHOyNRlcHfEdqiHcnjA.PwvvmvEQeCcDFheWWUROFiAzEvCc));
					tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.customControllerUid = ((boykxMiTARFhOPlSnWvIhmKkPYhc != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
					tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.categoryId = ((boykxMiTARFhOPlSnWvIhmKkPYhc2 != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc2.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
					tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.layoutId = ((boykxMiTARFhOPlSnWvIhmKkPYhc3 != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc3.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
					for (int i = 0; i < tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.actionElementMaps.Count; i++)
					{
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.vGqfBtiWEbHUqIgbPznTsfOvSyUcA vGqfBtiWEbHUqIgbPznTsfOvSyUcA = new UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.vGqfBtiWEbHUqIgbPznTsfOvSyUcA();
						vGqfBtiWEbHUqIgbPznTsfOvSyUcA.zDheMDeoxyLazXkOhBIAVgfuIFpsA = tqbneniaVjCHOyNRlcHfEdqiHcnjA;
						vGqfBtiWEbHUqIgbPznTsfOvSyUcA.YtQXPMJdcPJvZSkRAHHWVtEwLQbo = vGqfBtiWEbHUqIgbPznTsfOvSyUcA.zDheMDeoxyLazXkOhBIAVgfuIFpsA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.actionElementMaps[i];
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc boykxMiTARFhOPlSnWvIhmKkPYhc4 = this.RjOAaYpjByLHKeTDLsxFNrxYDYZn.TdtHqUrAaOPNFTidUtoYHxwbarXl.Find(new Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc>(vGqfBtiWEbHUqIgbPznTsfOvSyUcA.nMneXoRmeYbWdLnXmpeIWpgumBt));
						vGqfBtiWEbHUqIgbPznTsfOvSyUcA.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId = ((boykxMiTARFhOPlSnWvIhmKkPYhc4 != null) ? boykxMiTARFhOPlSnWvIhmKkPYhc4.IxFGvVXiWlqBgJqhkbJdpGUKEOwY : (-1));
						vGqfBtiWEbHUqIgbPznTsfOvSyUcA.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionCategoryId = ((this.RjOAaYpjByLHKeTDLsxFNrxYDYZn.InMEaNuwZgSdqrzxvikFDCYWEKXM.GetActionById(vGqfBtiWEbHUqIgbPznTsfOvSyUcA.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId) != null) ? this.RjOAaYpjByLHKeTDLsxFNrxYDYZn.InMEaNuwZgSdqrzxvikFDCYWEKXM.GetActionById(vGqfBtiWEbHUqIgbPznTsfOvSyUcA.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId).categoryId : 0);
					}
					ControllerMap_Editor controllerMap_Editor;
					if (tqbneniaVjCHOyNRlcHfEdqiHcnjA.EGauJkFGvUbHaioaBsOkeDScpGCt.nqwkdcvDfcaNFsblVaoyzEpMdvXBA)
					{
						controllerMap_Editor = tqbneniaVjCHOyNRlcHfEdqiHcnjA.EGauJkFGvUbHaioaBsOkeDScpGCt.MQceINxcWKRlzYfsUKwchvqcDbg;
						ControllerMap_Editor controllerMap_Editor2 = JsonTools.Clone<ControllerMap_Editor>(tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA);
						controllerMap_Editor2.actionElementMaps.Clear();
						Func<ActionElementMap, IList<ActionElementMap>, int> func = new Func<ActionElementMap, IList<ActionElementMap>, int>(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.fhEGslMnsHSJWFzjsEVApVpIcsoM.<>9.yXUsFoOKcfxpulTayibUZyrTEVAF);
						UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxwczXrIKxghMNDkeaBcEusJmzeEA<ActionElementMap>(controllerMap_Editor.actionElementMaps, tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.actionElementMaps, controllerMap_Editor2.actionElementMaps, func);
						tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA = controllerMap_Editor2;
					}
					else
					{
						this.RjOAaYpjByLHKeTDLsxFNrxYDYZn.InMEaNuwZgSdqrzxvikFDCYWEKXM.CreateCustomControllerMap(tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.categoryId, tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.customControllerUid, tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.layoutId);
						controllerMap_Editor = tqbneniaVjCHOyNRlcHfEdqiHcnjA.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[tqbneniaVjCHOyNRlcHfEdqiHcnjA.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.Count - 1];
					}
					tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA.id = controllerMap_Editor.id;
					int num = tqbneniaVjCHOyNRlcHfEdqiHcnjA.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON.IndexOf(controllerMap_Editor);
					tqbneniaVjCHOyNRlcHfEdqiHcnjA.EGauJkFGvUbHaioaBsOkeDScpGCt.aDHnqbshvOjeBAQIQmOZbAFxxDON[num] = tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA;
					return tqbneniaVjCHOyNRlcHfEdqiHcnjA.ZDjFeRwAtyClwCpqyfcUUwifMlthA;
				}

				// Token: 0x0400121D RID: 4637
				public List<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> qaZtAyUTxSzqWHBpHjuCjBmMjAcY;

				// Token: 0x0400121E RID: 4638
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.UxykCnTYhPQKQtADonaMrjWccMQq RjOAaYpjByLHKeTDLsxFNrxYDYZn;
			}

			// Token: 0x02000284 RID: 644
			[CompilerGenerated]
			private sealed class cYaODffAJyudZZnlqgxtyQuPQULg
			{
				// Token: 0x06001D0D RID: 7437 RVA: 0x00025463 File Offset: 0x00023663
				internal bool fWTVCygSonJZwkqnxlWsFarKxXEq(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.haAfkHMAxNrBfhyYtbIjadCzHKRgA == this.haAfkHMAxNrBfhyYtbIjadCzHKRgA;
				}

				// Token: 0x0400121F RID: 4639
				public int haAfkHMAxNrBfhyYtbIjadCzHKRgA;
			}

			// Token: 0x02000285 RID: 645
			[CompilerGenerated]
			private sealed class NVbrXpvgmENoMIWSgrqEpIdVqugi
			{
				// Token: 0x06001D0F RID: 7439 RVA: 0x00025473 File Offset: 0x00023673
				internal bool hnLfxUYPsugjtVEXexWWEvcHsUJe(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.haAfkHMAxNrBfhyYtbIjadCzHKRgA == this.kFaJtewDLCJYYRDHDjcLhlJMMduLA.customControllerUid;
				}

				// Token: 0x06001D10 RID: 7440 RVA: 0x00025488 File Offset: 0x00023688
				internal bool jnUzBkbsuwixSpVFrblsbNpLTGys(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.haAfkHMAxNrBfhyYtbIjadCzHKRgA == this.kFaJtewDLCJYYRDHDjcLhlJMMduLA.categoryId;
				}

				// Token: 0x06001D11 RID: 7441 RVA: 0x0002549D File Offset: 0x0002369D
				internal bool GIQCbzcjZnbynIWNPvLQcUCgiyUDA(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.haAfkHMAxNrBfhyYtbIjadCzHKRgA == this.kFaJtewDLCJYYRDHDjcLhlJMMduLA.layoutId;
				}

				// Token: 0x04001220 RID: 4640
				public ControllerMap_Editor kFaJtewDLCJYYRDHDjcLhlJMMduLA;

				// Token: 0x04001221 RID: 4641
				public Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> SXJeFCnRxVfbUBvvbVMMrvUiugMbA;

				// Token: 0x04001222 RID: 4642
				public Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> atdcUeCwYiyPtfvztuNYhdqXPrvmA;

				// Token: 0x04001223 RID: 4643
				public Predicate<UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc> gsOuTVIERkNXFmMMDgbOIxzoIYkv;
			}

			// Token: 0x02000286 RID: 646
			[CompilerGenerated]
			private sealed class TQBNENIaVjCHOyNRlcHfEdqiHcnjA
			{
				// Token: 0x06001D13 RID: 7443 RVA: 0x000254B2 File Offset: 0x000236B2
				internal bool HyhxAWKlQAPRUGWAwBgUjqBlAIVBA(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ZDjFeRwAtyClwCpqyfcUUwifMlthA.customControllerUid;
				}

				// Token: 0x06001D14 RID: 7444 RVA: 0x000254D2 File Offset: 0x000236D2
				internal bool jDEgAWcXiNenHOdJHpVTEoDXyZsG(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ZDjFeRwAtyClwCpqyfcUUwifMlthA.categoryId;
				}

				// Token: 0x06001D15 RID: 7445 RVA: 0x000254F2 File Offset: 0x000236F2
				internal bool PwvvmvEQeCcDFheWWUROFiAzEvCc(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ZDjFeRwAtyClwCpqyfcUUwifMlthA.layoutId;
				}

				// Token: 0x04001224 RID: 4644
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMap_Editor> EGauJkFGvUbHaioaBsOkeDScpGCt;

				// Token: 0x04001225 RID: 4645
				public ControllerMap_Editor ZDjFeRwAtyClwCpqyfcUUwifMlthA;
			}

			// Token: 0x02000287 RID: 647
			[CompilerGenerated]
			private sealed class vGqfBtiWEbHUqIgbPznTsfOvSyUcA
			{
				// Token: 0x06001D17 RID: 7447 RVA: 0x00025512 File Offset: 0x00023712
				internal bool nMneXoRmeYbWdLnXmpeIWpgumBt(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.zDheMDeoxyLazXkOhBIAVgfuIFpsA.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.YtQXPMJdcPJvZSkRAHHWVtEwLQbo._actionId;
				}

				// Token: 0x04001226 RID: 4646
				public ActionElementMap YtQXPMJdcPJvZSkRAHHWVtEwLQbo;

				// Token: 0x04001227 RID: 4647
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.TQBNENIaVjCHOyNRlcHfEdqiHcnjA zDheMDeoxyLazXkOhBIAVgfuIFpsA;
			}

			// Token: 0x02000288 RID: 648
			[CompilerGenerated]
			private sealed class DgLzZryjYaITmrqVMzNsZGgJURoB
			{
				// Token: 0x04001228 RID: 4648
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMapLayoutManager_RuleSet_Editor> EGauJkFGvUbHaioaBsOkeDScpGCt;
			}

			// Token: 0x02000289 RID: 649
			[CompilerGenerated]
			private sealed class qgsFpeIPJeDuNXgLKfPBXITdARJVA
			{
				// Token: 0x06001D1A RID: 7450 RVA: 0x00025537 File Offset: 0x00023737
				internal bool FiIfMriSCNgLYAKqfBjfINviCeite(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.kYlpBVhUIqzspgKLQCamPuGVigMc.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ieTifBuzjpVJrAOdDkgFkBMilhwm;
				}

				// Token: 0x04001229 RID: 4649
				public int ieTifBuzjpVJrAOdDkgFkBMilhwm;

				// Token: 0x0400122A RID: 4650
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.DgLzZryjYaITmrqVMzNsZGgJURoB kYlpBVhUIqzspgKLQCamPuGVigMc;
			}

			// Token: 0x0200028A RID: 650
			[CompilerGenerated]
			private sealed class GTqXemDZSmzWkTwZYtkVmmkrQeUA
			{
				// Token: 0x06001D1C RID: 7452 RVA: 0x00025557 File Offset: 0x00023757
				internal bool EcpciumAwxINpgeaRJFYQaDYDruAA(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.eOLsIobcuEvVvuPmkBQGaOlHxmnZ.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ieTifBuzjpVJrAOdDkgFkBMilhwm;
				}

				// Token: 0x0400122B RID: 4651
				public int ieTifBuzjpVJrAOdDkgFkBMilhwm;

				// Token: 0x0400122C RID: 4652
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.DgLzZryjYaITmrqVMzNsZGgJURoB eOLsIobcuEvVvuPmkBQGaOlHxmnZ;
			}

			// Token: 0x0200028B RID: 651
			[CompilerGenerated]
			private sealed class XWXIABUfZILufpWNIThGkFYyYDRo
			{
				// Token: 0x06001D1E RID: 7454 RVA: 0x00025577 File Offset: 0x00023777
				internal bool bNWBcfVLIhdAgamtMZWGqzjENldv(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.ZciQTmMZJvShvmmcrxLuZBPWvndt.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ieTifBuzjpVJrAOdDkgFkBMilhwm;
				}

				// Token: 0x0400122D RID: 4653
				public int ieTifBuzjpVJrAOdDkgFkBMilhwm;

				// Token: 0x0400122E RID: 4654
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.DgLzZryjYaITmrqVMzNsZGgJURoB ZciQTmMZJvShvmmcrxLuZBPWvndt;
			}

			// Token: 0x0200028C RID: 652
			[CompilerGenerated]
			private sealed class HOpjwvTUMVfUPMynRpRwncUNewQq
			{
				// Token: 0x0400122F RID: 4655
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.PxQOVieSnNVyAsQzkiwaFCTrepFGA<ControllerMapEnabler_RuleSet_Editor> EGauJkFGvUbHaioaBsOkeDScpGCt;
			}

			// Token: 0x0200028D RID: 653
			[CompilerGenerated]
			private sealed class iEblvGtCVEHqgBiuQrfBNXHUthnn
			{
				// Token: 0x06001D21 RID: 7457 RVA: 0x00025597 File Offset: 0x00023797
				internal bool LcIrnqMxDtKhVrJsvrdpKfzWBtEiA(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.kjhvcpGBufIWOTrGucVztSzKqpxp(this.PFawQrudYafyXffeHmcMYSnLyGvj.EGauJkFGvUbHaioaBsOkeDScpGCt.DeEYqqFcdUXTXhBjXPJJEkLONLes) == this.ieTifBuzjpVJrAOdDkgFkBMilhwm;
				}

				// Token: 0x04001230 RID: 4656
				public int ieTifBuzjpVJrAOdDkgFkBMilhwm;

				// Token: 0x04001231 RID: 4657
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.HOpjwvTUMVfUPMynRpRwncUNewQq PFawQrudYafyXffeHmcMYSnLyGvj;
			}

			// Token: 0x0200028E RID: 654
			[CompilerGenerated]
			private sealed class zQZAnYatXjTnhsaeNYMVEDpmMnaX<\u0001> where \u0001 : class
			{
				// Token: 0x04001232 RID: 4658
				public Func<\u0001, int> wffMjCNeofxNzWvwOuzifZyDpzEA;
			}

			// Token: 0x0200028F RID: 655
			[CompilerGenerated]
			private sealed class ZdfGXmSYLXTXQQIEdSONgTddMHjH<\u0001> where \u0001 : class
			{
				// Token: 0x06001D24 RID: 7460 RVA: 0x000255B7 File Offset: 0x000237B7
				internal bool GcdkaFhQTLwsfprwOEMDQLwwgBeB(UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.boykxMiTARFhOPlSnWvIhmKkPYhc A_1)
				{
					return A_1.IxFGvVXiWlqBgJqhkbJdpGUKEOwY == this.dBxIoZtmaqGfRkJwkZpJQzCuaWKCb.wffMjCNeofxNzWvwOuzifZyDpzEA.Invoke(this.ZDjFeRwAtyClwCpqyfcUUwifMlthA);
				}

				// Token: 0x04001233 RID: 4659
				public \u0001 ZDjFeRwAtyClwCpqyfcUUwifMlthA;

				// Token: 0x04001234 RID: 4660
				public UserData.opBjCzInhdBkJeRcqNlcbHPIWnBs.zQZAnYatXjTnhsaeNYMVEDpmMnaX<\u0001> dBxIoZtmaqGfRkJwkZpJQzCuaWKCb;
			}
		}

		// Token: 0x02000290 RID: 656
		[CompilerGenerated]
		[Serializable]
		private sealed class gPxvNcDcTYgqvbfzdxhjlHRRdliD
		{
			// Token: 0x06001D27 RID: 7463 RVA: 0x00089C54 File Offset: 0x00087E54
			internal void XsZeQPufJbHkBYphsNdsJhkTiBVK(List<Player_Editor.Mapping> A_1, int A_2)
			{
				if (A_1 == null)
				{
					return;
				}
				for (int i = A_1.Count - 1; i >= 0; i--)
				{
					if (A_1[i] == null || A_1[i].categoryId == A_2)
					{
						A_1.RemoveAt(i);
					}
				}
			}

			// Token: 0x06001D28 RID: 7464 RVA: 0x00089C98 File Offset: 0x00087E98
			internal void ifwakXJgmTqciLAiCcXKXxEvpMBD(List<Player_Editor.Mapping> A_1, int A_2)
			{
				if (A_1 == null)
				{
					return;
				}
				for (int i = A_1.Count - 1; i >= 0; i--)
				{
					if (A_1[i] == null || A_1[i].layoutId == A_2)
					{
						A_1.RemoveAt(i);
					}
				}
			}

			// Token: 0x06001D29 RID: 7465 RVA: 0x00089C98 File Offset: 0x00087E98
			internal void YRscTTMADYHgbGrgLjFINivwhZqhA(List<Player_Editor.Mapping> A_1, int A_2)
			{
				if (A_1 == null)
				{
					return;
				}
				for (int i = A_1.Count - 1; i >= 0; i--)
				{
					if (A_1[i] == null || A_1[i].layoutId == A_2)
					{
						A_1.RemoveAt(i);
					}
				}
			}

			// Token: 0x06001D2A RID: 7466 RVA: 0x00089C98 File Offset: 0x00087E98
			internal void QzpQsFTJnHjXasdcuERpqTWOzJNx(List<Player_Editor.Mapping> A_1, int A_2)
			{
				if (A_1 == null)
				{
					return;
				}
				for (int i = A_1.Count - 1; i >= 0; i--)
				{
					if (A_1[i] == null || A_1[i].layoutId == A_2)
					{
						A_1.RemoveAt(i);
					}
				}
			}

			// Token: 0x06001D2B RID: 7467 RVA: 0x00089C98 File Offset: 0x00087E98
			internal void EcywhFJYOamkeSYOQgkmMVLpzEXH(List<Player_Editor.Mapping> A_1, int A_2)
			{
				if (A_1 == null)
				{
					return;
				}
				for (int i = A_1.Count - 1; i >= 0; i--)
				{
					if (A_1[i] == null || A_1[i].layoutId == A_2)
					{
						A_1.RemoveAt(i);
					}
				}
			}

			// Token: 0x04001235 RID: 4661
			public static readonly UserData.gPxvNcDcTYgqvbfzdxhjlHRRdliD <>9 = new UserData.gPxvNcDcTYgqvbfzdxhjlHRRdliD();

			// Token: 0x04001236 RID: 4662
			public static Action<List<Player_Editor.Mapping>, int> <>9__195_0;

			// Token: 0x04001237 RID: 4663
			public static Action<List<Player_Editor.Mapping>, int> <>9__213_0;

			// Token: 0x04001238 RID: 4664
			public static Action<List<Player_Editor.Mapping>, int> <>9__229_0;

			// Token: 0x04001239 RID: 4665
			public static Action<List<Player_Editor.Mapping>, int> <>9__245_0;

			// Token: 0x0400123A RID: 4666
			public static Action<List<Player_Editor.Mapping>, int> <>9__261_0;
		}

		// Token: 0x02000291 RID: 657
		[CompilerGenerated]
		private sealed class lhKEaSiEJvybIORDvhmSkRcVvjXn
		{
			// Token: 0x06001D2D RID: 7469 RVA: 0x00089CDC File Offset: 0x00087EDC
			internal int uXWBDkglXiPhtvZllGAAIihQxqVD(ControllerMap_Editor A_1, ControllerMap_Editor A_2)
			{
				UserData.nMxPckldEySAJTiPAUZpnHpaWCXL nMxPckldEySAJTiPAUZpnHpaWCXL = new UserData.nMxPckldEySAJTiPAUZpnHpaWCXL();
				nMxPckldEySAJTiPAUZpnHpaWCXL.LCxdVoIkoaAsJuFHUjDjUELQvoWX = A_1;
				nMxPckldEySAJTiPAUZpnHpaWCXL.hpcuSyyHjElHoNQNrHdPMkUcdFQcA = A_2;
				int num = this.XmqrsnjHzwYFJTdSYNjVGxAoOKGI.FindIndex(new Predicate<InputLayout>(nMxPckldEySAJTiPAUZpnHpaWCXL.UgxorCMcbzrjsFwlnfqGLEeyXjRH));
				int num2 = this.XmqrsnjHzwYFJTdSYNjVGxAoOKGI.FindIndex(new Predicate<InputLayout>(nMxPckldEySAJTiPAUZpnHpaWCXL.lXSyOMofAZZFSHeFeGsCXfPDcgIJA));
				if (num > num2)
				{
					return 1;
				}
				if (num < num2)
				{
					return -1;
				}
				return 0;
			}

			// Token: 0x0400123B RID: 4667
			public List<InputLayout> XmqrsnjHzwYFJTdSYNjVGxAoOKGI;
		}

		// Token: 0x02000292 RID: 658
		[CompilerGenerated]
		private sealed class nMxPckldEySAJTiPAUZpnHpaWCXL
		{
			// Token: 0x06001D2F RID: 7471 RVA: 0x000255E3 File Offset: 0x000237E3
			internal bool UgxorCMcbzrjsFwlnfqGLEeyXjRH(InputLayout A_1)
			{
				return A_1.id == this.LCxdVoIkoaAsJuFHUjDjUELQvoWX.id;
			}

			// Token: 0x06001D30 RID: 7472 RVA: 0x000255F8 File Offset: 0x000237F8
			internal bool lXSyOMofAZZFSHeFeGsCXfPDcgIJA(InputLayout A_1)
			{
				return A_1.id == this.hpcuSyyHjElHoNQNrHdPMkUcdFQcA.id;
			}

			// Token: 0x0400123C RID: 4668
			public ControllerMap_Editor LCxdVoIkoaAsJuFHUjDjUELQvoWX;

			// Token: 0x0400123D RID: 4669
			public ControllerMap_Editor hpcuSyyHjElHoNQNrHdPMkUcdFQcA;
		}
	}
}
