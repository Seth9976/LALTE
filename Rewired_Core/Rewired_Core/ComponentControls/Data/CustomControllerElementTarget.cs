using System;
using UnityEngine;

namespace Rewired.ComponentControls.Data
{
	// Token: 0x0200042A RID: 1066
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Serializable]
	public class CustomControllerElementTarget
	{
		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06002A4F RID: 10831 RVA: 0x0002EB30 File Offset: 0x0002CD30
		public CustomControllerElementSelector element
		{
			get
			{
				return this._element;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06002A50 RID: 10832 RVA: 0x0002EB38 File Offset: 0x0002CD38
		// (set) Token: 0x06002A51 RID: 10833 RVA: 0x0002EB40 File Offset: 0x0002CD40
		public Pole valueContribution
		{
			get
			{
				return this._valueContribution;
			}
			set
			{
				this._valueContribution = value;
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06002A52 RID: 10834 RVA: 0x0002EB49 File Offset: 0x0002CD49
		// (set) Token: 0x06002A53 RID: 10835 RVA: 0x0002EB51 File Offset: 0x0002CD51
		internal CustomControllerElementTarget.ValueRange valueRange
		{
			get
			{
				return this._valueRange;
			}
			set
			{
				this._valueRange = value;
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06002A54 RID: 10836 RVA: 0x0002EB5A File Offset: 0x0002CD5A
		// (set) Token: 0x06002A55 RID: 10837 RVA: 0x0002EB62 File Offset: 0x0002CD62
		public bool invert
		{
			get
			{
				return this._invert;
			}
			set
			{
				this._invert = value;
			}
		}

		// Token: 0x06002A56 RID: 10838 RVA: 0x0002EB6B File Offset: 0x0002CD6B
		internal CustomControllerElementTarget()
		{
		}

		// Token: 0x06002A57 RID: 10839 RVA: 0x0002EB85 File Offset: 0x0002CD85
		internal CustomControllerElementTarget(CustomControllerElementSelector A_1)
		{
			this._element = A_1;
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x0002EBA6 File Offset: 0x0002CDA6
		internal void ClearElementCaches()
		{
			if (this._element == null)
			{
				return;
			}
			this._element.ClearCache();
		}

		// Token: 0x04001A16 RID: 6678
		[SerializeField]
		[Tooltip("The Custom Controller element.")]
		[CustomObfuscation(rename = false)]
		private CustomControllerElementSelector _element = new CustomControllerElementSelector
		{
			elementType = CustomControllerElementSelector.ElementType.Axis
		};

		// Token: 0x04001A17 RID: 6679
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private CustomControllerElementTarget.ValueRange _valueRange;

		// Token: 0x04001A18 RID: 6680
		[Tooltip("Should the final value be positive or negative?")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private Pole _valueContribution;

		// Token: 0x04001A19 RID: 6681
		[Tooltip("Should the final value be inverted?")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _invert;

		// Token: 0x0200042B RID: 1067
		[CustomObfuscation(rename = false)]
		internal enum ValueRange
		{
			// Token: 0x04001A1B RID: 6683
			[CustomObfuscation(rename = false)]
			Full,
			// Token: 0x04001A1C RID: 6684
			[CustomObfuscation(rename = false)]
			Positive,
			// Token: 0x04001A1D RID: 6685
			[CustomObfuscation(rename = false)]
			Negative
		}
	}
}
