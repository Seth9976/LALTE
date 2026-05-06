using System;
using System.Collections.Generic;
using System.ComponentModel;
using Rewired.Data.Mapping;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x02000258 RID: 600
	[EditorBrowsable(1)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Browsable(false)]
	[Serializable]
	public sealed class CustomController_Editor
	{
		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001A88 RID: 6792 RVA: 0x00023C7E File Offset: 0x00021E7E
		// (set) Token: 0x06001A89 RID: 6793 RVA: 0x00023C86 File Offset: 0x00021E86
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

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001A8A RID: 6794 RVA: 0x00023C8F File Offset: 0x00021E8F
		// (set) Token: 0x06001A8B RID: 6795 RVA: 0x00023C97 File Offset: 0x00021E97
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

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001A8C RID: 6796 RVA: 0x00023CA0 File Offset: 0x00021EA0
		// (set) Token: 0x06001A8D RID: 6797 RVA: 0x00023CA8 File Offset: 0x00021EA8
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

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001A8E RID: 6798 RVA: 0x00023CB1 File Offset: 0x00021EB1
		// (set) Token: 0x06001A8F RID: 6799 RVA: 0x00023CBE File Offset: 0x00021EBE
		public Guid typeGuid
		{
			get
			{
				return StringTools.ToGuid(this._typeGuidString);
			}
			internal set
			{
				this._typeGuidString = value.ToString();
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001A90 RID: 6800 RVA: 0x00023CD3 File Offset: 0x00021ED3
		// (set) Token: 0x06001A91 RID: 6801 RVA: 0x00023CDB File Offset: 0x00021EDB
		internal string typeGuidString
		{
			get
			{
				return this._typeGuidString;
			}
			set
			{
				this._typeGuidString = value;
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001A92 RID: 6802 RVA: 0x00023CE4 File Offset: 0x00021EE4
		// (set) Token: 0x06001A93 RID: 6803 RVA: 0x00023CEC File Offset: 0x00021EEC
		public List<ControllerElementIdentifier> elementIdentifiers
		{
			get
			{
				return this._elementIdentifiers;
			}
			internal set
			{
				this._elementIdentifiers = value;
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06001A94 RID: 6804 RVA: 0x00023CF5 File Offset: 0x00021EF5
		public List<CustomController_Editor.Axis> axes
		{
			get
			{
				return this._axes;
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001A95 RID: 6805 RVA: 0x00023CFD File Offset: 0x00021EFD
		public List<CustomController_Editor.Button> buttons
		{
			get
			{
				return this._buttons;
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001A96 RID: 6806 RVA: 0x00023D05 File Offset: 0x00021F05
		public int buttonCount
		{
			get
			{
				if (this.buttons == null)
				{
					return 0;
				}
				return this.buttons.Count;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001A97 RID: 6807 RVA: 0x00023D1C File Offset: 0x00021F1C
		public int axisCount
		{
			get
			{
				if (this.axes == null)
				{
					return 0;
				}
				return this.axes.Count;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001A98 RID: 6808 RVA: 0x00023D33 File Offset: 0x00021F33
		public IEnumerable<ControllerElementIdentifier> ElementIdentifiers
		{
			get
			{
				if (this._elementIdentifiers == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this._elementIdentifiers.Count; i = num + 1)
				{
					yield return this._elementIdentifiers[i];
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x00023D43 File Offset: 0x00021F43
		public CustomController_Editor()
		{
			this._axes = new List<CustomController_Editor.Axis>();
			this._buttons = new List<CustomController_Editor.Button>();
			this._elementIdentifiers = new List<ControllerElementIdentifier>();
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x0007F96C File Offset: 0x0007DB6C
		public CustomController_Editor(CustomController_Editor A_1)
		{
			this._name = A_1._name;
			this._descriptiveName = A_1._descriptiveName;
			this._id = A_1._id;
			this._typeGuidString = A_1._typeGuidString;
			if (A_1._elementIdentifiers != null)
			{
				this._elementIdentifiers = new List<ControllerElementIdentifier>(A_1._elementIdentifiers.Count);
				for (int i = 0; i < A_1._elementIdentifiers.Count; i++)
				{
					this._elementIdentifiers.Add(A_1._elementIdentifiers[i].Clone());
				}
			}
			if (A_1._axes != null)
			{
				this._axes = new List<CustomController_Editor.Axis>(A_1._axes.Count);
				for (int j = 0; j < A_1._axes.Count; j++)
				{
					this._axes.Add((CustomController_Editor.Axis)A_1._axes[j].Clone());
				}
			}
			if (A_1._buttons != null)
			{
				this._buttons = new List<CustomController_Editor.Button>(A_1._buttons.Count);
				for (int k = 0; k < A_1._buttons.Count; k++)
				{
					this._buttons.Add((CustomController_Editor.Button)A_1._buttons[k].Clone());
				}
			}
			this._elementIdentifierIdCounter = A_1._elementIdentifierIdCounter;
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x00023D6C File Offset: 0x00021F6C
		public CustomController_Editor Clone()
		{
			return new CustomController_Editor(this);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x0007FAB8 File Offset: 0x0007DCB8
		public string[] GetElementIdentifierNames()
		{
			int num = ((this._elementIdentifiers != null) ? this._elementIdentifiers.Count : 0);
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this._elementIdentifiers[i].name;
			}
			return array;
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x0007FB04 File Offset: 0x0007DD04
		public int[] GetElementIdentifierIds()
		{
			int num = ((this._elementIdentifiers != null) ? this._elementIdentifiers.Count : 0);
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this._elementIdentifiers[i].id;
			}
			return array;
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x0007FB50 File Offset: 0x0007DD50
		public string[] GetElementIdentifierNamesTypeSorted()
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			int axisCount = this.axisCount;
			for (int i = 0; i < axisCount; i++)
			{
				int num = this.IndexOfElementIdentifier(this.axes[i].elementIdentifierId);
				if (num >= 0)
				{
					list2.Add(this._elementIdentifiers[num].name);
				}
			}
			int buttonCount = this.buttonCount;
			for (int j = 0; j < buttonCount; j++)
			{
				int num2 = this.IndexOfElementIdentifier(this.buttons[j].elementIdentifierId);
				if (num2 >= 0)
				{
					list.Add(this._elementIdentifiers[num2].name);
				}
			}
			return ListTools.Combine<string>(list2, list).ToArray();
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x0007FC14 File Offset: 0x0007DE14
		public int[] GetElementIdentifierIdsTypeSorted()
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			int axisCount = this.axisCount;
			for (int i = 0; i < axisCount; i++)
			{
				list2.Add(this.axes[i].elementIdentifierId);
			}
			int buttonCount = this.buttonCount;
			for (int j = 0; j < buttonCount; j++)
			{
				list.Add(this.buttons[j].elementIdentifierId);
			}
			return ListTools.Combine<int>(list2, list).ToArray();
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x0007FC98 File Offset: 0x0007DE98
		public ControllerElementIdentifier[] GetElementIdentifiersTypeSorted()
		{
			List<ControllerElementIdentifier> list = new List<ControllerElementIdentifier>();
			List<ControllerElementIdentifier> list2 = new List<ControllerElementIdentifier>();
			int axisCount = this.axisCount;
			for (int i = 0; i < axisCount; i++)
			{
				int num = this.IndexOfElementIdentifier(this.axes[i].elementIdentifierId);
				if (num >= 0)
				{
					list2.Add(this._elementIdentifiers[num]);
				}
			}
			int buttonCount = this.buttonCount;
			for (int j = 0; j < buttonCount; j++)
			{
				int num2 = this.IndexOfElementIdentifier(this.buttons[j].elementIdentifierId);
				if (num2 >= 0)
				{
					list.Add(this._elementIdentifiers[num2]);
				}
			}
			return ListTools.Combine<ControllerElementIdentifier>(list2, list).ToArray();
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x0007FD50 File Offset: 0x0007DF50
		public bool ContainsElementIdentifier(int id)
		{
			int num = ((this._elementIdentifiers != null) ? this._elementIdentifiers.Count : 0);
			for (int i = 0; i < num; i++)
			{
				if (this._elementIdentifiers[i].id == id)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x0007FD98 File Offset: 0x0007DF98
		public int IndexOfElementIdentifier(int id)
		{
			int num = ((this._elementIdentifiers != null) ? this._elementIdentifiers.Count : 0);
			for (int i = 0; i < num; i++)
			{
				if (this._elementIdentifiers[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x0007FDE0 File Offset: 0x0007DFE0
		public ControllerElementIdentifier GetElementIdentifier(int id)
		{
			int num = this.IndexOfElementIdentifier(id);
			if (num < 0)
			{
				return null;
			}
			return this._elementIdentifiers[num];
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x0007FE08 File Offset: 0x0007E008
		internal ControllerElementType GetEffectiveElementIdentifierType(int elementIdentifierId)
		{
			ControllerElementIdentifier elementIdentifier = this.GetElementIdentifier(elementIdentifierId);
			if (elementIdentifier == null)
			{
				return ControllerElementType.Axis;
			}
			for (int i = 0; i < this.axisCount; i++)
			{
				if (this.axes[i].elementIdentifierId == elementIdentifier.id)
				{
					return ControllerElementType.Axis;
				}
			}
			for (int j = 0; j < this.buttonCount; j++)
			{
				if (this.buttons[j].elementIdentifierId == elementIdentifier.id)
				{
					return ControllerElementType.Button;
				}
			}
			return elementIdentifier.elementType;
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x0007FE80 File Offset: 0x0007E080
		internal bool GetEffectiveAxisRange(int elementIdentifierId, out AxisRange axisRange)
		{
			ControllerElementIdentifier elementIdentifier = this.GetElementIdentifier(elementIdentifierId);
			if (elementIdentifier == null)
			{
				axisRange = AxisRange.Full;
				return false;
			}
			for (int i = 0; i < this.axisCount; i++)
			{
				if (this.axes[i].elementIdentifierId == elementIdentifier.id)
				{
					axisRange = this.axes[i].range;
					if (this.axes[i].invert)
					{
						axisRange = InputTools.InvertAxisRange(axisRange);
					}
					return true;
				}
			}
			axisRange = AxisRange.Full;
			return false;
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x0007FEFC File Offset: 0x0007E0FC
		public string[] GetButtonNames()
		{
			int num = ((this._buttons != null) ? this._buttons.Count : 0);
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this._buttons[i].name;
			}
			return array;
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x0007FF48 File Offset: 0x0007E148
		public int[] GetButtonElementIdentifierIds()
		{
			int num = ((this._buttons != null) ? this._buttons.Count : 0);
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this._buttons[i].elementIdentifierId;
			}
			return array;
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x0007FF94 File Offset: 0x0007E194
		public string[] GetAxisNames()
		{
			int num = ((this._axes != null) ? this._axes.Count : 0);
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this._axes[i].name;
			}
			return array;
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x0007FFE0 File Offset: 0x0007E1E0
		public int[] GetAxisElementIdentifierIds()
		{
			int num = ((this._axes != null) ? this._axes.Count : 0);
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this._axes[i].elementIdentifierId;
			}
			return array;
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x0008002C File Offset: 0x0007E22C
		public string[] GetElementNames<T>() where T : CustomController_Editor.Element
		{
			if (typeof(T) == typeof(CustomController_Editor.Axis))
			{
				return this.GetAxisNames();
			}
			if (typeof(T) == typeof(CustomController_Editor.Button))
			{
				return this.GetButtonNames();
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x00023D74 File Offset: 0x00021F74
		public string[] GetElementNames(ControllerElementType type)
		{
			if (type == ControllerElementType.Axis)
			{
				return this.GetAxisNames();
			}
			if (type == ControllerElementType.Button)
			{
				return this.GetButtonNames();
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x00023D90 File Offset: 0x00021F90
		public int[] GetElementElementIdentifierIds(ControllerElementType type)
		{
			if (type == ControllerElementType.Axis)
			{
				return this.GetAxisElementIdentifierIds();
			}
			if (type == ControllerElementType.Button)
			{
				return this.GetButtonElementIdentifierIds();
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x00080078 File Offset: 0x0007E278
		public T GetElement<T>(int index) where T : CustomController_Editor.Element
		{
			if (index < 0)
			{
				return default(T);
			}
			if (typeof(T) == typeof(CustomController_Editor.Axis))
			{
				if (index >= this.axisCount)
				{
					return default(T);
				}
				return this._axes[index] as T;
			}
			else
			{
				if (typeof(T) != typeof(CustomController_Editor.Button))
				{
					throw new NotImplementedException();
				}
				if (index >= this.buttonCount)
				{
					return default(T);
				}
				return this._buttons[index] as T;
			}
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x00023DAC File Offset: 0x00021FAC
		public void AddElement(ControllerElementType type)
		{
			if (type == ControllerElementType.Axis)
			{
				this.AddAxis();
				return;
			}
			this.AddButton();
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x00023DBE File Offset: 0x00021FBE
		public void AddAxis()
		{
			this.axes.Add((CustomController_Editor.Axis)this.zAidWucVxqJNLDtxNJmaXwjiZfjhA(ControllerElementType.Axis));
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x00023DD7 File Offset: 0x00021FD7
		public void AddButton()
		{
			this.buttons.Add((CustomController_Editor.Button)this.zAidWucVxqJNLDtxNJmaXwjiZfjhA(ControllerElementType.Button));
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x00023DF0 File Offset: 0x00021FF0
		public void InsertElement(ControllerElementType type, int index)
		{
			if (type == ControllerElementType.Axis)
			{
				this.InsertAxis(index);
				return;
			}
			this.InsertButton(index);
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x00023E04 File Offset: 0x00022004
		public void InsertAxis(int index)
		{
			if (index < 0 || index >= this.axes.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.axes.Insert(index, (CustomController_Editor.Axis)this.zAidWucVxqJNLDtxNJmaXwjiZfjhA(ControllerElementType.Axis));
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x00023E3B File Offset: 0x0002203B
		public void InsertButton(int index)
		{
			if (index < 0 || index >= this.buttons.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.buttons.Insert(index, (CustomController_Editor.Button)this.zAidWucVxqJNLDtxNJmaXwjiZfjhA(ControllerElementType.Button));
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x00023E72 File Offset: 0x00022072
		public void DeleteElement(ControllerElementType type, int index)
		{
			if (type == ControllerElementType.Axis)
			{
				this.DeleteElement<CustomController_Editor.Axis>(index);
				return;
			}
			if (type == ControllerElementType.Button)
			{
				this.DeleteElement<CustomController_Editor.Button>(index);
				return;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x00080118 File Offset: 0x0007E318
		public void DeleteElement<T>(int index) where T : CustomController_Editor.Element
		{
			if (index < 0)
			{
				return;
			}
			T t;
			if (typeof(T) == typeof(CustomController_Editor.Axis))
			{
				if (index >= this.axisCount)
				{
					return;
				}
				t = this._axes[index] as T;
				this._axes.RemoveAt(index);
			}
			else
			{
				if (typeof(T) != typeof(CustomController_Editor.Button))
				{
					throw new NotImplementedException();
				}
				if (index >= this.buttonCount)
				{
					return;
				}
				t = this._buttons[index] as T;
				this._buttons.RemoveAt(index);
			}
			if (this._elementIdentifiers != null)
			{
				for (int i = this._elementIdentifiers.Count - 1; i >= 0; i--)
				{
					if (this._elementIdentifiers[i].id == t.elementIdentifierId)
					{
						this._elementIdentifiers.RemoveAt(i);
					}
				}
			}
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x00080204 File Offset: 0x0007E404
		public bool ReorderElement(ControllerElementType type, int index, bool offsetDown, bool offsetNow)
		{
			if (type == ControllerElementType.Axis)
			{
				List<CustomController_Editor.Axis> axes = this._axes;
				return axes != null && index >= 0 && index < axes.Count && ListTools.OffsetAtIndex<CustomController_Editor.Axis>(axes, index, offsetDown, offsetNow);
			}
			if (type == ControllerElementType.Button)
			{
				List<CustomController_Editor.Button> buttons = this._buttons;
				return buttons != null && index >= 0 && index < buttons.Count && ListTools.OffsetAtIndex<CustomController_Editor.Button>(buttons, index, offsetDown, offsetNow);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x00023E90 File Offset: 0x00022090
		public void DuplicateElement(ControllerElementType type, int index)
		{
			if (type == ControllerElementType.Axis)
			{
				this.sVdDSGfuHoqvBjAZsXGTkGrNIXnSA<CustomController_Editor.Axis>(index, this.axes);
				return;
			}
			if (type == ControllerElementType.Button)
			{
				this.sVdDSGfuHoqvBjAZsXGTkGrNIXnSA<CustomController_Editor.Button>(index, this.buttons);
				return;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x00080268 File Offset: 0x0007E468
		private void sVdDSGfuHoqvBjAZsXGTkGrNIXnSA<\u0001>(int A_1, List<\u0001> A_2) where \u0001 : CustomController_Editor.Element
		{
			if (A_2 == null || A_1 < 0 || A_1 >= A_2.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			\u0001 u = A_2[A_1];
			string text = StringTools.IterateName(u.name, -1, this.GetElementNames<\u0001>());
			ControllerElementIdentifier controllerElementIdentifier = this.vOJgxHbDrZBGxhMsFxwgalVOulWBb(u.elementIdentifierId, text);
			if (controllerElementIdentifier == null)
			{
				Logger.LogError("Element identifier is missing! Element cannot be duplicated!");
				return;
			}
			\u0001 u2 = (\u0001)((object)u.Clone());
			u2.elementIdentifierId = controllerElementIdentifier.id;
			u2.name = text;
			if (A_1 == A_2.Count - 1)
			{
				A_2.Add(u2);
				return;
			}
			A_2.Insert(A_1 + 1, u2);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x0008031C File Offset: 0x0007E51C
		private ControllerElementIdentifier vOJgxHbDrZBGxhMsFxwgalVOulWBb(int A_1, string A_2)
		{
			if (!this.ContainsElementIdentifier(A_1))
			{
				return null;
			}
			int num = this.IndexOfElementIdentifier(A_1);
			int elementIdentifierIdCounter = this._elementIdentifierIdCounter;
			this._elementIdentifierIdCounter++;
			ControllerElementIdentifier controllerElementIdentifier = new ControllerElementIdentifier(elementIdentifierIdCounter, A_2, this._elementIdentifiers[num].positiveName, this._elementIdentifiers[num].negativeName, this._elementIdentifiers[num].elementType, this._elementIdentifiers[num].compoundElementType, this._elementIdentifiers[num].isMappableOnPlatform);
			if (num == this._elementIdentifiers.Count - 1)
			{
				this._elementIdentifiers.Add(controllerElementIdentifier);
			}
			else
			{
				this._elementIdentifiers.Insert(num + 1, controllerElementIdentifier);
			}
			return controllerElementIdentifier;
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x000803DC File Offset: 0x0007E5DC
		private CustomController_Editor.Element zAidWucVxqJNLDtxNJmaXwjiZfjhA(ControllerElementType A_1)
		{
			if (A_1 == ControllerElementType.Axis)
			{
				string text = StringTools.IterateName("Axis", -1, this.GetAxisNames());
				ControllerElementIdentifier controllerElementIdentifier = this.wdyyDyrkKswQpCtuBtzRGclLmvCA(A_1, text, string.Empty, string.Empty);
				return new CustomController_Editor.Axis(text)
				{
					elementIdentifierId = controllerElementIdentifier.id
				};
			}
			if (A_1 == ControllerElementType.Button)
			{
				string text2 = StringTools.IterateName("Button", -1, this.GetButtonNames());
				ControllerElementIdentifier controllerElementIdentifier2 = this.wdyyDyrkKswQpCtuBtzRGclLmvCA(A_1, text2, string.Empty, string.Empty);
				return new CustomController_Editor.Button(text2)
				{
					elementIdentifierId = controllerElementIdentifier2.id
				};
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x00080468 File Offset: 0x0007E668
		private ControllerElementIdentifier wdyyDyrkKswQpCtuBtzRGclLmvCA(ControllerElementType A_1, string A_2, string A_3, string A_4)
		{
			int elementIdentifierIdCounter = this._elementIdentifierIdCounter;
			this._elementIdentifierIdCounter++;
			ControllerElementIdentifier controllerElementIdentifier = new ControllerElementIdentifier(elementIdentifierIdCounter, A_2, A_3, A_4, A_1, true);
			this._elementIdentifiers.Add(controllerElementIdentifier);
			return controllerElementIdentifier;
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x000804A4 File Offset: 0x0007E6A4
		internal HardwareControllerMap_Game CreateGameHardwareMap()
		{
			int axisCount = this.axisCount;
			int buttonCount = this.buttonCount;
			int[] array = new int[buttonCount];
			int[] array2 = new int[axisCount];
			AxisCalibrationData[] array3 = new AxisCalibrationData[axisCount];
			AxisRange[] array4 = new AxisRange[axisCount];
			HardwareAxisInfo[] array5 = new HardwareAxisInfo[axisCount];
			HardwareButtonInfo[] array6 = new HardwareButtonInfo[buttonCount];
			for (int i = 0; i < buttonCount; i++)
			{
				array[i] = this._buttons[i].elementIdentifierId;
				array6[i] = new HardwareButtonInfo();
			}
			for (int j = 0; j < axisCount; j++)
			{
				array2[j] = this._axes[j].elementIdentifierId;
				array3[j] = new AxisCalibrationData(true, this._axes[j].deadZone, this._axes[j].zero, this._axes[j].min, this._axes[j].max, this._axes[j].invert, !this._axes[j].doNotCalibrateRange, this._axes[j].sensitivityType, this._axes[j].sensitivity, UnityTools.Copy(this._axes[j].sensitivityCurve));
				array4[j] = this._axes[j].range;
				array5[j] = MiscTools.DeepClone<HardwareAxisInfo>(this._axes[j].axisInfo) ?? HardwareAxisInfo.Default;
			}
			ControllerElementIdentifier[] elementIdentifiersTypeSorted = this.GetElementIdentifiersTypeSorted();
			return new HardwareControllerMap_Game(this._name, this._id, elementIdentifiersTypeSorted, array, array2, array3, array4, array5, array6, null);
		}

		// Token: 0x0400112F RID: 4399
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _name;

		// Token: 0x04001130 RID: 4400
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private string _descriptiveName;

		// Token: 0x04001131 RID: 4401
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int _id;

		// Token: 0x04001132 RID: 4402
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _typeGuidString;

		// Token: 0x04001133 RID: 4403
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private List<ControllerElementIdentifier> _elementIdentifiers;

		// Token: 0x04001134 RID: 4404
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private List<CustomController_Editor.Axis> _axes;

		// Token: 0x04001135 RID: 4405
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<CustomController_Editor.Button> _buttons;

		// Token: 0x04001136 RID: 4406
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int _elementIdentifierIdCounter;

		// Token: 0x02000259 RID: 601
		[EditorBrowsable(1)]
		[Browsable(false)]
		[Serializable]
		public abstract class Element
		{
			// Token: 0x06001ABD RID: 6845 RVA: 0x0001212C File Offset: 0x0001032C
			public Element()
			{
			}

			// Token: 0x06001ABE RID: 6846 RVA: 0x00023EBA File Offset: 0x000220BA
			public Element(string A_1, int A_2)
			{
				this.name = A_1;
				this.elementIdentifierId = A_2;
			}

			// Token: 0x06001ABF RID: 6847
			public abstract CustomController_Editor.Element Clone();

			// Token: 0x04001137 RID: 4407
			public int elementIdentifierId;

			// Token: 0x04001138 RID: 4408
			public string name;
		}

		// Token: 0x0200025A RID: 602
		[EditorBrowsable(1)]
		[Browsable(false)]
		[Serializable]
		public sealed class Button : CustomController_Editor.Element
		{
			// Token: 0x06001AC0 RID: 6848 RVA: 0x00023ED0 File Offset: 0x000220D0
			public Button()
			{
			}

			// Token: 0x06001AC1 RID: 6849 RVA: 0x00023ED8 File Offset: 0x000220D8
			public Button(string A_1)
				: base(A_1, -1)
			{
			}

			// Token: 0x06001AC2 RID: 6850 RVA: 0x00023EE2 File Offset: 0x000220E2
			public Button(string A_1, int A_2)
				: base(A_1, A_2)
			{
			}

			// Token: 0x06001AC3 RID: 6851 RVA: 0x00023EEC File Offset: 0x000220EC
			public Button(CustomController_Editor.Button A_1)
				: base(A_1.name, A_1.elementIdentifierId)
			{
			}

			// Token: 0x06001AC4 RID: 6852 RVA: 0x00023F00 File Offset: 0x00022100
			public override CustomController_Editor.Element Clone()
			{
				return new CustomController_Editor.Button(this);
			}
		}

		// Token: 0x0200025B RID: 603
		[EditorBrowsable(1)]
		[Browsable(false)]
		[Serializable]
		public sealed class Axis : CustomController_Editor.Element
		{
			// Token: 0x06001AC5 RID: 6853 RVA: 0x00023F08 File Offset: 0x00022108
			public Axis()
			{
			}

			// Token: 0x06001AC6 RID: 6854 RVA: 0x00080664 File Offset: 0x0007E864
			public Axis(string A_1)
				: base(A_1, -1)
			{
				this.range = AxisRange.Full;
				this.invert = false;
				this.deadZone = 0f;
				this.zero = 0f;
				this.min = -1f;
				this.max = 1f;
				this.sensitivity = 1f;
				this.sensitivityType = AxisSensitivityType.Multiplier;
				this.sensitivityCurve = AnimationCurve.Linear(-1f, 1f, 1f, 1f);
				this.axisInfo = new HardwareAxisInfo(AxisCoordinateMode.Absolute, false, -1f, SpecialAxisType.None);
			}

			// Token: 0x06001AC7 RID: 6855 RVA: 0x00080710 File Offset: 0x0007E910
			[Obsolete("This constructor should not longer be used.", false)]
			public Axis(string A_1, string A_2, string A_3, int A_4, AxisRange A_5, bool A_6, float A_7, float A_8, float A_9, float A_10, bool A_11, HardwareAxisInfo A_12)
				: base(A_1, A_4)
			{
				this.range = A_5;
				this.invert = A_6;
				this.deadZone = A_7;
				this.zero = A_8;
				this.min = A_9;
				this.max = A_10;
				this.doNotCalibrateRange = A_11;
				this.axisInfo = MiscTools.DeepClone<HardwareAxisInfo>(A_12) ?? HardwareAxisInfo.Default;
				this.sensitivity = 1f;
				this.sensitivityType = AxisSensitivityType.Multiplier;
				this.sensitivityCurve = AnimationCurve.Linear(-1f, 1f, 1f, 1f);
			}

			// Token: 0x06001AC8 RID: 6856 RVA: 0x000807BC File Offset: 0x0007E9BC
			public Axis(CustomController_Editor.Axis A_1)
				: base(A_1.name, A_1.elementIdentifierId)
			{
				this.range = A_1.range;
				this.invert = A_1.invert;
				this.deadZone = A_1.deadZone;
				this.zero = A_1.zero;
				this.min = A_1.min;
				this.max = A_1.max;
				this.doNotCalibrateRange = A_1.doNotCalibrateRange;
				this.sensitivity = A_1.sensitivity;
				this.sensitivityType = A_1.sensitivityType;
				this.sensitivityCurve = UnityTools.Copy(A_1.sensitivityCurve);
				this.axisInfo = MiscTools.DeepClone<HardwareAxisInfo>(A_1.axisInfo) ?? HardwareAxisInfo.Default;
			}

			// Token: 0x06001AC9 RID: 6857 RVA: 0x00023F26 File Offset: 0x00022126
			public override CustomController_Editor.Element Clone()
			{
				return new CustomController_Editor.Axis(this);
			}

			// Token: 0x04001139 RID: 4409
			public AxisRange range;

			// Token: 0x0400113A RID: 4410
			public bool invert;

			// Token: 0x0400113B RID: 4411
			public float deadZone;

			// Token: 0x0400113C RID: 4412
			public float zero;

			// Token: 0x0400113D RID: 4413
			public float min;

			// Token: 0x0400113E RID: 4414
			public float max;

			// Token: 0x0400113F RID: 4415
			public bool doNotCalibrateRange;

			// Token: 0x04001140 RID: 4416
			public AxisSensitivityType sensitivityType;

			// Token: 0x04001141 RID: 4417
			public float sensitivity = 1f;

			// Token: 0x04001142 RID: 4418
			public AnimationCurve sensitivityCurve;

			// Token: 0x04001143 RID: 4419
			public HardwareAxisInfo axisInfo = HardwareAxisInfo.Default;
		}
	}
}
