using System;
using UnityEngine;

namespace Rewired.ComponentControls.Data
{
	// Token: 0x0200042D RID: 1069
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Serializable]
	public class CustomControllerElementTargetSetForBoolean : CustomControllerElementTargetSet
	{
		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06002A5D RID: 10845 RVA: 0x0002EBBC File Offset: 0x0002CDBC
		public CustomControllerElementTarget target
		{
			get
			{
				return this._target;
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06002A5E RID: 10846 RVA: 0x0001301E File Offset: 0x0001121E
		internal override int targetCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700098C RID: 2444
		internal override CustomControllerElementTarget this[int index]
		{
			get
			{
				if (index == 0)
				{
					return this._target;
				}
				throw new IndexOutOfRangeException();
			}
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x0002EBD5 File Offset: 0x0002CDD5
		internal CustomControllerElementTargetSetForBoolean()
		{
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x0002EC02 File Offset: 0x0002CE02
		internal CustomControllerElementTargetSetForBoolean(CustomControllerElementTarget A_1)
		{
			this._target = A_1;
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x0002EC36 File Offset: 0x0002CE36
		internal override void ClearElementCaches()
		{
			if (this._target == null)
			{
				return;
			}
			this._target.ClearElementCaches();
		}

		// Token: 0x04001A1E RID: 6686
		private const int WsoUoAmfpudfZSltcJPCUJSqeauGA = 1;

		// Token: 0x04001A1F RID: 6687
		[Tooltip("The target element.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private CustomControllerElementTarget _target = new CustomControllerElementTarget(new CustomControllerElementSelector
		{
			elementType = CustomControllerElementSelector.ElementType.Button
		})
		{
			valueRange = CustomControllerElementTarget.ValueRange.Positive,
			valueContribution = Pole.Positive
		};
	}
}
