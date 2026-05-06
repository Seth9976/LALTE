using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;

namespace Rewired
{
	// Token: 0x02000124 RID: 292
	public abstract class ControllerMapWithAxes : ControllerMap
	{
		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x0001A5B3 File Offset: 0x000187B3
		public int axisMapCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
				{
					return 0;
				}
				return this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x0001A5E5 File Offset: 0x000187E5
		public IList<ActionElementMap> AxisMaps
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
				}
				return this.zBqZzasfeEdAaHPfnHHQpQVTXzzh;
			}
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0001A60C File Offset: 0x0001880C
		public ControllerMapWithAxes()
		{
			this.EudzFpCPJJAVZnXKHEWphWhlHbIr = new AList<ActionElementMap>();
			this.zBqZzasfeEdAaHPfnHHQpQVTXzzh = new ReadOnlyCollection<ActionElementMap>(this.EudzFpCPJJAVZnXKHEWphWhlHbIr);
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00058298 File Offset: 0x00056498
		public ControllerMapWithAxes(ControllerMapWithAxes A_1)
			: base(A_1)
		{
			this.EudzFpCPJJAVZnXKHEWphWhlHbIr = new AList<ActionElementMap>();
			this.zBqZzasfeEdAaHPfnHHQpQVTXzzh = new ReadOnlyCollection<ActionElementMap>(this.EudzFpCPJJAVZnXKHEWphWhlHbIr);
			if (A_1.EudzFpCPJJAVZnXKHEWphWhlHbIr != null)
			{
				int count = A_1.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
				for (int i = 0; i < count; i++)
				{
					this.OHnMLYxUWrpKPOHorAtVATFEqVkaA(new ActionElementMap(A_1.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]));
				}
			}
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00058300 File Offset: 0x00056500
		public override bool ContainsAction(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (base.ContainsAction(actionId))
			{
				return true;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return false;
			}
			int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]._actionId == actionId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0005836C File Offset: 0x0005656C
		public override bool CreateElementMap(int actionId, Pole axisContribution, int elementIdentifierId, ControllerElementType elementType, AxisRange axisRange, bool invert, out ActionElementMap result)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				result = null;
				return false;
			}
			if (base.CreateElementMap(actionId, axisContribution, elementIdentifierId, elementType, axisRange, invert, out result))
			{
				return true;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(elementType))
			{
				return false;
			}
			ActionElementMap actionElementMap = new ActionElementMap(actionId, elementType, elementIdentifierId, axisContribution, axisRange, invert);
			base.BakeElementMap(actionElementMap);
			this.OHnMLYxUWrpKPOHorAtVATFEqVkaA(actionElementMap);
			result = actionElementMap;
			return true;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x000583DC File Offset: 0x000565DC
		public override bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, int elementIdentifierId, ControllerElementType elementType, AxisRange axisRange, bool invert, out ActionElementMap result)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				result = null;
				return false;
			}
			if (base.ReplaceElementMap(elementMapId, actionId, axisContribution, elementIdentifierId, elementType, axisRange, invert, out result))
			{
				return true;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(elementType))
			{
				return false;
			}
			ActionElementMap elementMap = this.GetElementMap(elementMapId);
			if (elementMap == null)
			{
				return false;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(elementMap._elementType))
			{
				this.DeleteElementMap(elementMapId);
				elementMap._elementType = ControllerElementType.Axis;
				this.OHnMLYxUWrpKPOHorAtVATFEqVkaA(elementMap);
			}
			if (this.IloiTNyuWRnQutxWfferfHmyJLAw(elementMapId) < 0)
			{
				return false;
			}
			ControllerMap.NwduVKWvEnxkIdNqcaQiCKHbclxb(elementMap, actionId, axisContribution, elementIdentifierId, elementType, axisRange, invert);
			base.BakeElementMap(elementMap);
			result = elementMap;
			return true;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00058484 File Offset: 0x00056684
		public override bool DeleteElementMap(int elementMapId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (base.DeleteElementMap(elementMapId))
			{
				return true;
			}
			int num = this.IloiTNyuWRnQutxWfferfHmyJLAw(elementMapId);
			if (num < 0)
			{
				return false;
			}
			this.qQUevjUuofVipAQFCKFfEJlVMfYy(elementMapId, num);
			return true;
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0001A630 File Offset: 0x00018830
		public override bool DeleteElementMapsWithAction(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.DeleteElementMapsWithAction(ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false));
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x0001A65F File Offset: 0x0001885F
		public override bool DeleteElementMapsWithAction(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return base.DeleteElementMapsWithAction(actionId) | this.DeleteAxisMapsWithAction(actionId);
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x000584D0 File Offset: 0x000566D0
		public override ActionElementMap GetElementMap(int elementMapId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			ActionElementMap elementMap = base.GetElementMap(elementMapId);
			if (elementMap != null)
			{
				return elementMap;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return null;
			}
			int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i].HmgGGbdglhzdnCdelKEWIQOfpoRbc == elementMapId)
				{
					return this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				}
			}
			return null;
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00019E3D File Offset: 0x0001803D
		public override ActionElementMap GetFirstElementMapWithAction(int actionId)
		{
			return this.GetFirstElementMapWithAction(actionId, false);
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x0005854C File Offset: 0x0005674C
		public override ActionElementMap GetFirstElementMapWithAction(int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (actionId < 0)
			{
				return null;
			}
			ActionElementMap firstElementMapWithAction = base.GetFirstElementMapWithAction(actionId, skipDisabledMaps);
			if (firstElementMapWithAction != null)
			{
				return firstElementMapWithAction;
			}
			int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			for (int i = 0; i < count; i++)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (actionElementMap._actionId == actionId && (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					return actionElementMap;
				}
			}
			return null;
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x000585C4 File Offset: 0x000567C4
		internal override ActionElementMap HhoMnIHacFSEqzFRznrQNGGPgbyZ(Predicate<ActionElementMap> A_1, bool A_2)
		{
			ActionElementMap actionElementMap = base.HhoMnIHacFSEqzFRznrQNGGPgbyZ(A_1, A_2);
			if (actionElementMap != null)
			{
				return actionElementMap;
			}
			return this.ldiIDMEiIJCgeVVcyqHIYJLOyXOfA(A_1, A_2);
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0001A68B File Offset: 0x0001888B
		internal override int vvFEFLfZeimStnOqUPspJngBkMQDb(Predicate<ActionElementMap> A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			return base.vvFEFLfZeimStnOqUPspJngBkMQDb(A_1, A_2, A_3, A_4) + this.vCwVeoyVXcSqNpWbclDwdDLAtynl(A_1, A_2, A_3, true);
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0001A6A3 File Offset: 0x000188A3
		public override void ClearElementMaps()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			base.ClearElementMaps();
			this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Clear();
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x000585E8 File Offset: 0x000567E8
		public ActionElementMap GetAxisMap(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null || index < 0 || index >= this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count)
			{
				return null;
			}
			return this.EudzFpCPJJAVZnXKHEWphWhlHbIr[index];
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0001A6D0 File Offset: 0x000188D0
		public ActionElementMap[] GetAxisMaps()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			return this.GetAxisMaps(false);
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00058638 File Offset: 0x00056838
		public ActionElementMap[] GetAxisMaps(bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			if (!skipDisabledMaps)
			{
				return ListTools.ToArray<ActionElementMap>(this.EudzFpCPJJAVZnXKHEWphWhlHbIr);
			}
			int axisMapCount = this.axisMapCount;
			List<ActionElementMap> list = new List<ActionElementMap>(axisMapCount);
			for (int i = 0; i < axisMapCount; i++)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					list.Add(actionElementMap);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0001A6F8 File Offset: 0x000188F8
		public int GetAxisMaps(bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.HRcRQtnhacErqgfRQGuolJWRlpjoA(skipDisabledMaps, results, false);
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x000586B0 File Offset: 0x000568B0
		public ActionElementMap[] GetAxisMapsWithAction(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			InputAction inputAction = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.pUPiNUtjuwTnatUqXcHdmhDkfcIDA(actionName, true);
			if (inputAction == null)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			return this.GetAxisMapsWithAction(inputAction.id);
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0001A71E File Offset: 0x0001891E
		public ActionElementMap[] GetAxisMapsWithAction(int actionId)
		{
			return this.GetAxisMapsWithAction(actionId, false);
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00058700 File Offset: 0x00056900
		public ActionElementMap[] GetAxisMapsWithAction(string actionName, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			InputAction inputAction = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.pUPiNUtjuwTnatUqXcHdmhDkfcIDA(actionName, true);
			if (inputAction == null)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			return this.GetAxisMapsWithAction(inputAction.id, skipDisabledMaps);
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00058750 File Offset: 0x00056950
		public ActionElementMap[] GetAxisMapsWithAction(int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.array;
			}
			if (actionId < 0)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			int axisMapCount = this.axisMapCount;
			if (axisMapCount == 0)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			int num = 0;
			for (int i = 0; i < axisMapCount; i++)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (actionElementMap._actionId == actionId && (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					num++;
				}
			}
			if (num == 0)
			{
				return EmptyObjects<ActionElementMap>.array;
			}
			ActionElementMap[] array = new ActionElementMap[num];
			int num2 = 0;
			for (int j = 0; j < axisMapCount; j++)
			{
				ActionElementMap actionElementMap2 = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[j];
				if (actionElementMap2._actionId == actionId && (!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					array[num2] = actionElementMap2;
					num2++;
				}
			}
			return array;
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00058824 File Offset: 0x00056A24
		public int GetAxisMapsWithAction(string actionName, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			InputAction inputAction = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.pUPiNUtjuwTnatUqXcHdmhDkfcIDA(actionName, true);
			if (inputAction == null)
			{
				ListTools.TryClear<ActionElementMap>(results);
				return 0;
			}
			return this.GetAxisMapsWithAction(inputAction.id, results);
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0001A728 File Offset: 0x00018928
		public int GetAxisMapsWithAction(int actionId, List<ActionElementMap> results)
		{
			return this.GetAxisMapsWithAction(actionId, false, results);
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00058874 File Offset: 0x00056A74
		public int GetAxisMapsWithAction(string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			InputAction inputAction = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.pUPiNUtjuwTnatUqXcHdmhDkfcIDA(actionName, true);
			if (inputAction == null)
			{
				ListTools.TryClear<ActionElementMap>(results);
				return 0;
			}
			return this.GetAxisMapsWithAction(inputAction.id, skipDisabledMaps, results);
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0001A733 File Offset: 0x00018933
		public int GetAxisMapsWithAction(int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.KPoCgLAFnmMIyIzpgXyDcLFKptiWB(actionId, skipDisabledMaps, results, false);
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x000588C4 File Offset: 0x00056AC4
		public IEnumerable<ActionElementMap> AxisMapsWithAction(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<ActionElementMap>.EmptyReadOnlyIListT;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.AxisMapsWithAction(num);
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0001A75A File Offset: 0x0001895A
		public IEnumerable<ActionElementMap> AxisMapsWithAction(int actionId)
		{
			return this.AxisMapsWithAction(actionId, false);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00058904 File Offset: 0x00056B04
		public IEnumerable<ActionElementMap> AxisMapsWithAction(string actionName, bool skipDisabledMaps)
		{
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.AxisMapsWithAction(num, skipDisabledMaps);
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0001A764 File Offset: 0x00018964
		public IEnumerable<ActionElementMap> AxisMapsWithAction(int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			if (actionId < 0)
			{
				yield break;
			}
			foreach (ActionElementMap actionElementMap in this.AxisMaps)
			{
				if (actionElementMap._actionId == actionId && (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					yield return actionElementMap;
				}
			}
			IEnumerator<ActionElementMap> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0001A782 File Offset: 0x00018982
		public ActionElementMap GetFirstAxisMapWithAction(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			return this.GetFirstAxisMapWithAction(actionId, false);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00058928 File Offset: 0x00056B28
		public ActionElementMap GetFirstAxisMapWithAction(string actionName)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetFirstAxisMapWithAction(num);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00058964 File Offset: 0x00056B64
		public ActionElementMap GetFirstAxisMapWithAction(int actionId, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (actionId < 0)
			{
				return null;
			}
			IList<ActionElementMap> axisMaps = this.AxisMaps;
			int count = axisMaps.Count;
			for (int i = 0; i < count; i++)
			{
				ActionElementMap actionElementMap = axisMaps[i];
				if (actionElementMap._actionId == actionId && (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					return actionElementMap;
				}
			}
			return null;
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x000589CC File Offset: 0x00056BCC
		public ActionElementMap GetFirstAxisMapWithAction(string actionName, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			int num = ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false);
			return this.GetFirstAxisMapWithAction(num, skipDisabledMaps);
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0001A7A7 File Offset: 0x000189A7
		public ActionElementMap GetFirstAxisMapMatch(Predicate<ActionElementMap> predicate)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			return this.ldiIDMEiIJCgeVVcyqHIYJLOyXOfA(predicate, false);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00058A0C File Offset: 0x00056C0C
		internal ActionElementMap ldiIDMEiIJCgeVVcyqHIYJLOyXOfA(Predicate<ActionElementMap> A_1, bool A_2)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("predicate");
			}
			IList<ActionElementMap> axisMaps = this.AxisMaps;
			int axisMapCount = this.axisMapCount;
			try
			{
				for (int i = 0; i < axisMapCount; i++)
				{
					ActionElementMap actionElementMap = axisMaps[i];
					if ((!A_2 || actionElementMap.enabled) && A_1.Invoke(actionElementMap))
					{
						return actionElementMap;
					}
				}
			}
			catch (Exception ex)
			{
				ReInput.HandleCallbackException("ControllerMap.GetFirstAxisMapMatch", ex);
			}
			return null;
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x0001A7CC File Offset: 0x000189CC
		public int GetAxisMapMatches(Predicate<ActionElementMap> predicate, List<ActionElementMap> results)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			return this.vCwVeoyVXcSqNpWbclDwdDLAtynl(predicate, false, results, false);
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x00058A88 File Offset: 0x00056C88
		internal int vCwVeoyVXcSqNpWbclDwdDLAtynl(Predicate<ActionElementMap> A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("predicate");
			}
			if (A_3 == null)
			{
				throw new ArgumentNullException("results");
			}
			int num = 0;
			if (!A_4)
			{
				A_3.Clear();
			}
			else
			{
				num = A_3.Count;
			}
			IList<ActionElementMap> axisMaps = this.AxisMaps;
			int axisMapCount = this.axisMapCount;
			try
			{
				for (int i = 0; i < axisMapCount; i++)
				{
					ActionElementMap actionElementMap = axisMaps[i];
					if ((!A_2 || actionElementMap.enabled) && A_1.Invoke(actionElementMap))
					{
						A_3.Add(actionElementMap);
					}
				}
			}
			catch (Exception ex)
			{
				ReInput.HandleCallbackException("ControllerMap.GetAxisMapMatches", ex);
			}
			return A_3.Count - num;
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x00058B34 File Offset: 0x00056D34
		public void ForEachAxisMapMatch(Predicate<ActionElementMap> predicate, Action<ActionElementMap> actionToPerform)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			if (actionToPerform == null)
			{
				throw new ArgumentNullException("actionToPerform");
			}
			int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			try
			{
				for (int i = 0; i < count; i++)
				{
					ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
					if (predicate.Invoke(actionElementMap))
					{
						actionToPerform.Invoke(actionElementMap);
					}
				}
			}
			catch (Exception ex)
			{
				ReInput.HandleCallbackException("ControllerMap.ForEachAxisMapMatch", ex);
			}
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0001A7F3 File Offset: 0x000189F3
		public bool DeleteAxisMapsWithAction(string actionName)
		{
			return this.DeleteAxisMapsWithAction(ReInput.ZoOYVYXyKWEXDsGoVwPqOHfygLal.mNNYTSkSpgdbvRduSGIPFrtWZXPT(actionName, false));
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00058BCC File Offset: 0x00056DCC
		public bool DeleteAxisMapsWithAction(int actionId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (actionId < 0)
			{
				return false;
			}
			int axisMapCount = this.axisMapCount;
			if (axisMapCount == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = axisMapCount - 1; i >= 0; i--)
			{
				if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i] != null && this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]._actionId == actionId)
				{
					this.qQUevjUuofVipAQFCKFfEJlVMfYy(this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i].HmgGGbdglhzdnCdelKEWIQOfpoRbc, i);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00058C54 File Offset: 0x00056E54
		public int SetAllAxisMapsEnabled(bool state)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			int num = 0;
			int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			for (int i = 0; i < count; i++)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg != state)
				{
					actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg = state;
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00058CB8 File Offset: 0x00056EB8
		public override bool DoesElementAssignmentConflict(ControllerMap controllerMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (controllerMap == null)
			{
				return false;
			}
			if (base.DoesElementAssignmentConflict(controllerMap, skipDisabledMaps))
			{
				return true;
			}
			ControllerMapWithAxes controllerMapWithAxes = controllerMap as ControllerMapWithAxes;
			if (controllerMapWithAxes == null)
			{
				return false;
			}
			if (skipDisabledMaps && (!this._enabled || !controllerMapWithAxes._enabled))
			{
				return false;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return false;
			}
			IList<ActionElementMap> axisMaps = controllerMapWithAxes.AxisMaps;
			if (axisMaps == null)
			{
				return false;
			}
			int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			int count2 = axisMaps.Count;
			for (int i = 0; i < count; i++)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					for (int j = 0; j < count2; j++)
					{
						ActionElementMap actionElementMap2 = axisMaps[j];
						if ((!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.CheckForAssignmentConflict(actionElementMap2))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x00058D9C File Offset: 0x00056F9C
		public override bool DoesElementAssignmentConflict(ActionElementMap actionElementMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (actionElementMap == null)
			{
				return false;
			}
			if (base.DoesElementAssignmentConflict(actionElementMap, skipDisabledMaps))
			{
				return true;
			}
			if (skipDisabledMaps && (!this._enabled || !actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
			{
				return false;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return false;
			}
			for (int i = 0; i < this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count; i++)
			{
				ActionElementMap actionElementMap2 = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if ((!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap2.CheckForAssignmentConflict(actionElementMap))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x00058E30 File Offset: 0x00057030
		public override bool DoesElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (base.DoesElementAssignmentConflict(conflictCheck, skipDisabledMaps))
			{
				return true;
			}
			if (skipDisabledMaps && !this._enabled)
			{
				return false;
			}
			if (conflictCheck.elementAssignmentType != ElementAssignmentType.FullAxis && conflictCheck.elementAssignmentType != ElementAssignmentType.SplitAxis)
			{
				return false;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return false;
			}
			ElementAssignment elementAssignment = conflictCheck.ToElementAssignment();
			for (int i = 0; i < this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count; i++)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if ((!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc != conflictCheck.elementMapId && actionElementMap.CheckForAssignmentConflict(elementAssignment))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0001A807 File Offset: 0x00018A07
		public override IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ControllerMap controllerMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			if (controllerMap == null)
			{
				yield break;
			}
			foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in this.qNqdRaFYglUMNtUMLsPzPoHCFcoMA(controllerMap, skipDisabledMaps))
			{
				yield return elementAssignmentConflictInfo;
			}
			IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
			ControllerMapWithAxes controllerMapWithAxes = controllerMap as ControllerMapWithAxes;
			if (controllerMapWithAxes == null)
			{
				yield break;
			}
			if (skipDisabledMaps && (!this._enabled || !controllerMapWithAxes._enabled))
			{
				yield break;
			}
			IList<ActionElementMap> axisMaps = controllerMapWithAxes.AxisMaps;
			if (axisMaps == null)
			{
				yield break;
			}
			int count = axisMaps.Count;
			int num;
			for (int i = 0; i < this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count; i = num + 1)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					for (int j = 0; j < count; j = num + 1)
					{
						ActionElementMap actionElementMap2 = axisMaps[j];
						if ((!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.CheckForAssignmentConflict(actionElementMap2))
						{
							yield return new ElementAssignmentConflictInfo(true, ReInput.mapping.GetMapCategory(this._categoryId).userAssignable, -1, this._controllerType, this._controllerId, this._id, actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionElementMap._actionId, actionElementMap._elementType, actionElementMap._elementIdentifierId, actionElementMap.keyCode, actionElementMap.modifierKeyFlags);
						}
						num = j;
					}
					actionElementMap = null;
				}
				num = i;
			}
			yield break;
			yield break;
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0001A825 File Offset: 0x00018A25
		public override IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ActionElementMap actionElementMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			if (actionElementMap == null)
			{
				yield break;
			}
			foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in this.ngwbwzEKSXumNZPzsOYOiQiUAojT(actionElementMap, skipDisabledMaps))
			{
				yield return elementAssignmentConflictInfo;
			}
			IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
			if (skipDisabledMaps && (!this._enabled || !actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
			{
				yield break;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				yield break;
			}
			int num;
			for (int i = 0; i < this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count; i = num + 1)
			{
				ActionElementMap actionElementMap2 = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if ((!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap2.CheckForAssignmentConflict(actionElementMap))
				{
					yield return new ElementAssignmentConflictInfo(true, ReInput.mapping.GetMapCategory(this._categoryId).userAssignable, -1, this._controllerType, this._controllerId, this._id, actionElementMap2.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionElementMap2._actionId, actionElementMap2._elementType, actionElementMap2._elementIdentifierId, actionElementMap2.keyCode, actionElementMap2.modifierKeyFlags);
				}
				num = i;
			}
			yield break;
			yield break;
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0001A843 File Offset: 0x00018A43
		public override IEnumerable<ElementAssignmentConflictInfo> ElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			foreach (ElementAssignmentConflictInfo elementAssignmentConflictInfo in this.nloGgNrEZEdIRDIoCoQXIdOwLBym(conflictCheck, skipDisabledMaps))
			{
				yield return elementAssignmentConflictInfo;
			}
			IEnumerator<ElementAssignmentConflictInfo> enumerator = null;
			if (skipDisabledMaps && !this._enabled)
			{
				yield break;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				yield break;
			}
			ElementAssignment elementAssignment = conflictCheck.ToElementAssignment();
			int num;
			for (int i = 0; i < this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count; i = num + 1)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if ((!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc != conflictCheck.elementMapId && actionElementMap.CheckForAssignmentConflict(elementAssignment))
				{
					yield return new ElementAssignmentConflictInfo(true, ReInput.mapping.GetMapCategory(this._categoryId).userAssignable, -1, this._controllerType, this._controllerId, this._id, actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc, actionElementMap._actionId, actionElementMap._elementType, actionElementMap._elementIdentifierId, actionElementMap.keyCode, actionElementMap.modifierKeyFlags);
				}
				num = i;
			}
			yield break;
			yield break;
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00058EE4 File Offset: 0x000570E4
		public override int RemoveElementAssignmentConflicts(ControllerMap controllerMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			if (controllerMap == null)
			{
				return 0;
			}
			int num = base.RemoveElementAssignmentConflicts(controllerMap, skipDisabledMaps);
			ControllerMapWithAxes controllerMapWithAxes = controllerMap as ControllerMapWithAxes;
			if (controllerMapWithAxes == null)
			{
				return num;
			}
			if (skipDisabledMaps && (!this._enabled || !controllerMapWithAxes._enabled))
			{
				return num;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return num;
			}
			IList<ActionElementMap> axisMaps = controllerMapWithAxes.AxisMaps;
			if (axisMaps == null)
			{
				return num;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory != null && !mapCategory.userAssignable)
			{
				return num;
			}
			int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			int count2 = axisMaps.Count;
			for (int i = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count - 1; i >= 0; i--)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					for (int j = 0; j < count2; j++)
					{
						ActionElementMap actionElementMap2 = axisMaps[j];
						if ((!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.CheckForAssignmentConflict(actionElementMap2))
						{
							this.qQUevjUuofVipAQFCKFfEJlVMfYy(actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc, i);
							num++;
							break;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00059004 File Offset: 0x00057204
		public override int RemoveElementAssignmentConflicts(ActionElementMap actionElementMap, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			if (actionElementMap == null)
			{
				return 0;
			}
			int num = base.RemoveElementAssignmentConflicts(actionElementMap, skipDisabledMaps);
			if (skipDisabledMaps && (!this._enabled || !actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
			{
				return num;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory == null)
			{
				return num;
			}
			if (!mapCategory.userAssignable)
			{
				return num;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return num;
			}
			for (int i = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count - 1; i >= 0; i--)
			{
				ActionElementMap actionElementMap2 = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if ((!skipDisabledMaps || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap2.CheckForAssignmentConflict(actionElementMap))
				{
					this.qQUevjUuofVipAQFCKFfEJlVMfYy(actionElementMap2.HmgGGbdglhzdnCdelKEWIQOfpoRbc, i);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x000590C4 File Offset: 0x000572C4
		public override int RemoveElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0;
			}
			int num = base.RemoveElementAssignmentConflicts(conflictCheck, skipDisabledMaps);
			if (skipDisabledMaps && !this._enabled)
			{
				return num;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return num;
			}
			if (conflictCheck.elementAssignmentType != ElementAssignmentType.FullAxis && conflictCheck.elementAssignmentType != ElementAssignmentType.SplitAxis)
			{
				return num;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory == null)
			{
				return num;
			}
			if (!mapCategory.userAssignable)
			{
				return num;
			}
			ElementAssignment elementAssignment = conflictCheck.ToElementAssignment();
			for (int i = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count - 1; i >= 0; i--)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if ((!skipDisabledMaps || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc != conflictCheck.elementMapId && actionElementMap.CheckForAssignmentConflict(elementAssignment))
				{
					this.qQUevjUuofVipAQFCKFfEJlVMfYy(actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc, i);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x000591A8 File Offset: 0x000573A8
		internal override int gevypJiMULcqIcrLjEOYLkLusqcbA(ControllerMap A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			int num = base.gevypJiMULcqIcrLjEOYLkLusqcbA(A_1, A_2, A_3, A_4);
			ControllerMapWithAxes controllerMapWithAxes = A_1 as ControllerMapWithAxes;
			if (controllerMapWithAxes == null)
			{
				return num;
			}
			if (A_2 && (!this._enabled || !controllerMapWithAxes._enabled))
			{
				return num;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return num;
			}
			IList<ActionElementMap> axisMaps = controllerMapWithAxes.AxisMaps;
			if (axisMaps == null)
			{
				return num;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory != null && !mapCategory.userAssignable)
			{
				return num;
			}
			int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			int count2 = axisMaps.Count;
			for (int i = 0; i < count; i++)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					for (int j = 0; j < count2; j++)
					{
						ActionElementMap actionElementMap2 = axisMaps[j];
						if ((!A_2 || actionElementMap2.rxtlvrHnUnMbylxERfREDYZtKkxg) && actionElementMap.CheckForAssignmentConflict(actionElementMap2))
						{
							actionElementMap.enabled = false;
							if (A_3 != null)
							{
								A_3.Add(actionElementMap);
							}
							num++;
							break;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x000592A0 File Offset: 0x000574A0
		internal override int gevypJiMULcqIcrLjEOYLkLusqcbA(ActionElementMap A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			int num = base.gevypJiMULcqIcrLjEOYLkLusqcbA(A_1, A_2, A_3, A_4);
			if (A_1 == null)
			{
				return num;
			}
			if (A_2 && (!this._enabled || !A_1.rxtlvrHnUnMbylxERfREDYZtKkxg))
			{
				return num;
			}
			if (A_1.elementIdentifierId < 0)
			{
				return num;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory == null)
			{
				return num;
			}
			if (!mapCategory.userAssignable)
			{
				return num;
			}
			int axisMapCount = this.axisMapCount;
			for (int i = 0; i < axisMapCount; i++)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg && A_1.CheckForAssignmentConflict(actionElementMap))
				{
					actionElementMap.enabled = false;
					if (A_3 != null)
					{
						A_3.Add(actionElementMap);
					}
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0005934C File Offset: 0x0005754C
		internal override int gevypJiMULcqIcrLjEOYLkLusqcbA(ElementAssignmentConflictCheck A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			int num = base.gevypJiMULcqIcrLjEOYLkLusqcbA(A_1, A_2, A_3, A_4);
			if (A_2 && !this._enabled)
			{
				return num;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return num;
			}
			if (A_1.elementAssignmentType != ElementAssignmentType.FullAxis && A_1.elementAssignmentType != ElementAssignmentType.SplitAxis)
			{
				return num;
			}
			InputMapCategory mapCategory = ReInput.mapping.GetMapCategory(this._categoryId);
			if (mapCategory == null)
			{
				return num;
			}
			if (!mapCategory.userAssignable)
			{
				return num;
			}
			ElementAssignment elementAssignment = A_1.ToElementAssignment();
			int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			for (int i = 0; i < count; i++)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg && actionElementMap.HmgGGbdglhzdnCdelKEWIQOfpoRbc != A_1.elementMapId && actionElementMap.CheckForAssignmentConflict(elementAssignment))
				{
					actionElementMap.enabled = false;
					if (A_3 != null)
					{
						A_3.Add(actionElementMap);
					}
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00059420 File Offset: 0x00057620
		public string[] GetAxisNames()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return EmptyObjects<string>.array;
			}
			int axisMapCount = this.axisMapCount;
			if (axisMapCount == 0)
			{
				return null;
			}
			string[] array = new string[axisMapCount];
			for (int i = 0; i < axisMapCount; i++)
			{
				array[i] = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i].elementIdentifierName;
			}
			return array;
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000C0B RID: 3083 RVA: 0x0001A861 File Offset: 0x00018A61
		internal AList<ActionElementMap> UWwYbLncqUyvftDOAICeceHqNGFrA
		{
			get
			{
				return (AList<ActionElementMap>)this.EudzFpCPJJAVZnXKHEWphWhlHbIr;
			}
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00059480 File Offset: 0x00057680
		internal override bool keyVcwaaUbFEQGpgSepEkWTAQRXjA(ActionElementMap A_1)
		{
			if (base.keyVcwaaUbFEQGpgSepEkWTAQRXjA(A_1))
			{
				return true;
			}
			ControllerElementType elementType = A_1._elementType;
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(elementType))
			{
				return false;
			}
			this.OHnMLYxUWrpKPOHorAtVATFEqVkaA(A_1);
			return true;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x000594B4 File Offset: 0x000576B4
		internal override int FQqnRkBpqvgwXRZwnsRKZiefYBoe(List<ActionElementMap> A_1, bool A_2)
		{
			base.FQqnRkBpqvgwXRZwnsRKZiefYBoe(A_1, A_2);
			int count = A_1.Count;
			int count2 = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			for (int i = 0; i < count2; i++)
			{
				if (!A_2 || this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i].rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					A_1.Add(this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]);
				}
			}
			return A_1.Count - count;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0005951C File Offset: 0x0005771C
		internal override ActionElementMap acRrmgIWFZfKpXPeDDuwrwmeiioH(int A_1, int A_2, ControllerElementType A_3)
		{
			ActionElementMap actionElementMap = base.acRrmgIWFZfKpXPeDDuwrwmeiioH(A_1, A_2, A_3);
			if (actionElementMap != null)
			{
				return actionElementMap;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_3))
			{
				return null;
			}
			int num = this.otDGvtIhloImvPxvUPVHafjBFKsGA(A_1, A_2, A_3);
			if (num < 0)
			{
				return null;
			}
			if (A_3 == ControllerElementType.Axis)
			{
				return this.EudzFpCPJJAVZnXKHEWphWhlHbIr[num];
			}
			throw new NotImplementedException();
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00059568 File Offset: 0x00057768
		internal override int PxblpLjaejFcitHavLOFnjcZfrkn(int A_1, List<ActionElementMap> A_2, bool A_3)
		{
			if (A_2 == null)
			{
				throw new ArgumentNullException("results");
			}
			int num = (A_3 ? A_2.Count : 0);
			base.PxblpLjaejFcitHavLOFnjcZfrkn(A_1, A_2, A_3);
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return A_2.Count - num;
			}
			int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]._elementIdentifierId == A_1)
				{
					A_2.Add(this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]);
				}
			}
			return A_2.Count - num;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x000595F4 File Offset: 0x000577F4
		internal override bool FfRRLWELEthhFeaejToIcNruvrLI(int A_1, int A_2, ControllerElementType A_3)
		{
			if (base.FfRRLWELEthhFeaejToIcNruvrLI(A_1, A_2, A_3))
			{
				return true;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_3))
			{
				return false;
			}
			if (A_3 == ControllerElementType.Axis)
			{
				int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
				for (int i = 0; i < count; i++)
				{
					if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]._elementIdentifierId == A_1 && this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]._actionId == A_2)
					{
						return true;
					}
				}
				return false;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00059668 File Offset: 0x00057868
		internal override int otDGvtIhloImvPxvUPVHafjBFKsGA(int A_1, int A_2, ControllerElementType A_3)
		{
			int num = base.otDGvtIhloImvPxvUPVHafjBFKsGA(A_1, A_2, A_3);
			if (num >= 0)
			{
				return num;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_3))
			{
				return -1;
			}
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return -1;
			}
			if (A_3 == ControllerElementType.Axis)
			{
				int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
				for (int i = 0; i < count; i++)
				{
					if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]._elementIdentifierId == A_1 && this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]._actionId == A_2)
					{
						return i;
					}
				}
				return -1;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x000596E8 File Offset: 0x000578E8
		internal int IloiTNyuWRnQutxWfferfHmyJLAw(int A_1)
		{
			if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr == null)
			{
				return -1;
			}
			int count = this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i].HmgGGbdglhzdnCdelKEWIQOfpoRbc == A_1)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00059730 File Offset: 0x00057930
		internal int HRcRQtnhacErqgfRQGuolJWRlpjoA(bool A_1, List<ActionElementMap> A_2, bool A_3)
		{
			if (A_2 == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!A_3)
			{
				A_2.Clear();
			}
			int axisMapCount = this.axisMapCount;
			int num = 0;
			for (int i = 0; i < axisMapCount; i++)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (!A_1 || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg)
				{
					A_2.Add(actionElementMap);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00059790 File Offset: 0x00057990
		internal int KPoCgLAFnmMIyIzpgXyDcLFKptiWB(int A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			if (A_3 == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!A_4)
			{
				A_3.Clear();
			}
			if (A_1 < 0)
			{
				return 0;
			}
			int axisMapCount = this.axisMapCount;
			int num = 0;
			for (int i = 0; i < axisMapCount; i++)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (actionElementMap._actionId == A_1 && (!A_2 || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					A_3.Add(actionElementMap);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00059800 File Offset: 0x00057A00
		internal override int nDgYqhAMSneaPKKYlPYvjxsDhLvr(int A_1, bool A_2, List<ActionElementMap> A_3, bool A_4)
		{
			int num = base.nDgYqhAMSneaPKKYlPYvjxsDhLvr(A_1, A_2, A_3, A_4);
			if (A_1 < 0)
			{
				return num;
			}
			int axisMapCount = this.axisMapCount;
			for (int i = 0; i < axisMapCount; i++)
			{
				ActionElementMap actionElementMap = this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				if (actionElementMap._actionId == A_1 && (!A_2 || actionElementMap.rxtlvrHnUnMbylxERfREDYZtKkxg))
				{
					A_3.Add(actionElementMap);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00059860 File Offset: 0x00057A60
		internal override ActionElementMap XiIaNFXLuWCPuWgcTKVWqbuTgWuN(IControllerElementTarget A_1, bool A_2, int A_3, bool A_4, out bool A_5)
		{
			ActionElementMap actionElementMap = base.XiIaNFXLuWCPuWgcTKVWqbuTgWuN(A_1, A_2, A_3, A_4, out A_5);
			if (actionElementMap != null)
			{
				return actionElementMap;
			}
			if (A_5)
			{
				return null;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_1.elementType))
			{
				return null;
			}
			int axisMapCount = this.axisMapCount;
			int elementIdentifierId = A_1.elementIdentifierId;
			for (int i = 0; i < axisMapCount; i++)
			{
				if ((!A_2 || this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]._actionId == A_3) && (!A_4 || this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i].rxtlvrHnUnMbylxERfREDYZtKkxg) && this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i].IsTarget(A_1))
				{
					return this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i];
				}
			}
			return null;
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00059904 File Offset: 0x00057B04
		internal override int XphqCEMbOFbMrDeYgzmnDAFZglzb(IControllerElementTarget A_1, bool A_2, int A_3, bool A_4, List<ActionElementMap> A_5, bool A_6, out bool A_7)
		{
			int num = base.XphqCEMbOFbMrDeYgzmnDAFZglzb(A_1, A_2, A_3, A_4, A_5, A_6, out A_7);
			if (A_7)
			{
				return num;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_1.elementType))
			{
				return num;
			}
			int axisMapCount = this.axisMapCount;
			int elementIdentifierId = A_1.elementIdentifierId;
			for (int i = 0; i < axisMapCount; i++)
			{
				if ((!A_2 || this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]._actionId == A_3) && (!A_4 || this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i].rxtlvrHnUnMbylxERfREDYZtKkxg) && this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i].IsTarget(A_1))
				{
					A_5.Add(this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i]);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0001A86E File Offset: 0x00018A6E
		internal override bool CKARhTOaFelHmSmkgDunaMctpNZVA(ActionElementMap A_1)
		{
			if (base.CKARhTOaFelHmSmkgDunaMctpNZVA(A_1))
			{
				return true;
			}
			if (A_1 == null)
			{
				return false;
			}
			if (!this.xCjicnVBkjRaZdGrvBrKFGNuTdUrA(A_1._elementType))
			{
				return false;
			}
			this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Add(A_1);
			base.hvZHdRKFBQJPBmhTSwxEsGDAmIeW(A_1);
			return true;
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x0001A8A4 File Offset: 0x00018AA4
		private bool xCjicnVBkjRaZdGrvBrKFGNuTdUrA(ControllerElementType A_1)
		{
			return A_1 == ControllerElementType.Axis;
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0001A8AC File Offset: 0x00018AAC
		private void qQUevjUuofVipAQFCKFfEJlVMfYy(int A_1, int A_2)
		{
			base.jAWYhzCDowfuXwmEAbOMCPvPqkrtA(A_1);
			if (A_2 < 0 || A_2 >= this.axisMapCount)
			{
				return;
			}
			this.EudzFpCPJJAVZnXKHEWphWhlHbIr.RemoveAt(A_2);
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0001A8CF File Offset: 0x00018ACF
		private void OHnMLYxUWrpKPOHorAtVATFEqVkaA(ActionElementMap A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.EudzFpCPJJAVZnXKHEWphWhlHbIr.Add(A_1);
			base.hvZHdRKFBQJPBmhTSwxEsGDAmIeW(A_1);
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0001A8E8 File Offset: 0x00018AE8
		private void HMrThJnViBDVVoNRqEfCBzKsbmWGb(ActionElementMap A_1, int A_2)
		{
			if (A_1 == null)
			{
				return;
			}
			if (A_2 < 0 || A_2 >= this.axisMapCount)
			{
				return;
			}
			base.qnvvtLlNfxCEGAAmkvIKTRxJqKQJA(this.EudzFpCPJJAVZnXKHEWphWhlHbIr[A_2].HmgGGbdglhzdnCdelKEWIQOfpoRbc, A_1);
			this.EudzFpCPJJAVZnXKHEWphWhlHbIr[A_2] = A_1;
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x000599B0 File Offset: 0x00057BB0
		internal override void pFVQOtgFncFGEWHPrisDJFpuUFSSA(SerializedObject A_1)
		{
			base.pFVQOtgFncFGEWHPrisDJFpuUFSSA(A_1);
			int axisMapCount = this.axisMapCount;
			List<object> list = new List<object>();
			A_1.Add<List<object>>("axisMaps", list, SerializedObject.FieldOptions.None);
			for (int i = 0; i < axisMapCount; i++)
			{
				if (this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i] != null)
				{
					list.Add(this.EudzFpCPJJAVZnXKHEWphWhlHbIr[i].OJELLTcbTjFhSTQFZfrZDCWoifPjb());
				}
			}
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x00059A10 File Offset: 0x00057C10
		internal override bool xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject A_1)
		{
			bool flag = base.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(A_1);
			if (!flag)
			{
				this.ClearElementMaps();
				flag = true;
			}
			SerializedObject serializedObject = null;
			if (A_1.TryGetDeserializedValueByRef<SerializedObject>("axisMaps", ref serializedObject) && serializedObject != null)
			{
				for (int i = 0; i < serializedObject.count; i++)
				{
					SerializedObject serializedObject2;
					if (serializedObject.TryGetDeserializedValue<SerializedObject>(i, out serializedObject2) || serializedObject2 == null)
					{
						ActionElementMap actionElementMap = new ActionElementMap();
						actionElementMap.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(serializedObject2);
						if (ActionElementMap.FNzOSxObDNOIEOlvRxKzPQCAAiBu(actionElementMap))
						{
							this.OHnMLYxUWrpKPOHorAtVATFEqVkaA(actionElementMap);
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0001A921 File Offset: 0x00018B21
		[DebuggerHidden]
		[CompilerGenerated]
		private IEnumerable<ElementAssignmentConflictInfo> qNqdRaFYglUMNtUMLsPzPoHCFcoMA(ControllerMap A_1, bool A_2)
		{
			return base.ElementAssignmentConflicts(A_1, A_2);
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0001A92B File Offset: 0x00018B2B
		[DebuggerHidden]
		[CompilerGenerated]
		private IEnumerable<ElementAssignmentConflictInfo> ngwbwzEKSXumNZPzsOYOiQiUAojT(ActionElementMap A_1, bool A_2)
		{
			return base.ElementAssignmentConflicts(A_1, A_2);
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0001A935 File Offset: 0x00018B35
		[DebuggerHidden]
		[CompilerGenerated]
		private IEnumerable<ElementAssignmentConflictInfo> nloGgNrEZEdIRDIoCoQXIdOwLBym(ElementAssignmentConflictCheck A_1, bool A_2)
		{
			return base.ElementAssignmentConflicts(A_1, A_2);
		}

		// Token: 0x040007C7 RID: 1991
		private readonly IList<ActionElementMap> EudzFpCPJJAVZnXKHEWphWhlHbIr;

		// Token: 0x040007C8 RID: 1992
		private readonly ReadOnlyCollection<ActionElementMap> zBqZzasfeEdAaHPfnHHQpQVTXzzh;
	}
}
