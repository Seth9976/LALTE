using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000133 RID: 307
	[Serializable]
	public sealed class InputAction
	{
		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x0001AE5F File Offset: 0x0001905F
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x0001AE67 File Offset: 0x00019067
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

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x0001AE70 File Offset: 0x00019070
		// (set) Token: 0x06000CC7 RID: 3271 RVA: 0x0001AE78 File Offset: 0x00019078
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

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0001AE81 File Offset: 0x00019081
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x0001AE89 File Offset: 0x00019089
		public InputActionType type
		{
			get
			{
				return this._type;
			}
			internal set
			{
				this._type = value;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x0001AE92 File Offset: 0x00019092
		// (set) Token: 0x06000CCB RID: 3275 RVA: 0x0001AE9A File Offset: 0x0001909A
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

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x0005B860 File Offset: 0x00059A60
		// (set) Token: 0x06000CCD RID: 3277 RVA: 0x0001AEA3 File Offset: 0x000190A3
		public string positiveDescriptiveName
		{
			get
			{
				if (!Application.isPlaying || !string.IsNullOrEmpty(this._positiveDescriptiveName))
				{
					return this._positiveDescriptiveName;
				}
				if (string.IsNullOrEmpty(this.luTjnFypyrTwrRpOVfQQHXdFVxxO))
				{
					this.luTjnFypyrTwrRpOVfQQHXdFVxxO = this._descriptiveName + " +";
				}
				return this.luTjnFypyrTwrRpOVfQQHXdFVxxO;
			}
			internal set
			{
				this._positiveDescriptiveName = value;
				this.luTjnFypyrTwrRpOVfQQHXdFVxxO = string.Empty;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x0005B8B4 File Offset: 0x00059AB4
		// (set) Token: 0x06000CCF RID: 3279 RVA: 0x0001AEB7 File Offset: 0x000190B7
		public string negativeDescriptiveName
		{
			get
			{
				if (!Application.isPlaying || !string.IsNullOrEmpty(this._negativeDescriptiveName))
				{
					return this._negativeDescriptiveName;
				}
				if (string.IsNullOrEmpty(this.llWGosXhAzNnQwOOQTTYDdzMYhCh))
				{
					this.llWGosXhAzNnQwOOQTTYDdzMYhCh = this._descriptiveName + " -";
				}
				return this.llWGosXhAzNnQwOOQTTYDdzMYhCh;
			}
			internal set
			{
				this._negativeDescriptiveName = value;
				this.llWGosXhAzNnQwOOQTTYDdzMYhCh = string.Empty;
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x0001AECB File Offset: 0x000190CB
		// (set) Token: 0x06000CD1 RID: 3281 RVA: 0x0001AED3 File Offset: 0x000190D3
		public int behaviorId
		{
			get
			{
				return this._behaviorId;
			}
			internal set
			{
				this._behaviorId = value;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x0001AEDC File Offset: 0x000190DC
		// (set) Token: 0x06000CD3 RID: 3283 RVA: 0x0001AEE4 File Offset: 0x000190E4
		public int categoryId
		{
			get
			{
				return this._categoryId;
			}
			internal set
			{
				this._categoryId = value;
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x0001AEED File Offset: 0x000190ED
		// (set) Token: 0x06000CD5 RID: 3285 RVA: 0x0001AEF5 File Offset: 0x000190F5
		public bool userAssignable
		{
			get
			{
				return this._userAssignable;
			}
			internal set
			{
				this._userAssignable = value;
			}
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0001212C File Offset: 0x0001032C
		public InputAction()
		{
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0005B908 File Offset: 0x00059B08
		public InputAction(InputAction A_1)
		{
			this._id = A_1._id;
			this._name = A_1._name;
			this._type = A_1._type;
			this._descriptiveName = A_1._descriptiveName;
			this._positiveDescriptiveName = A_1._positiveDescriptiveName;
			this._negativeDescriptiveName = A_1._negativeDescriptiveName;
			this._behaviorId = A_1._behaviorId;
			this._userAssignable = A_1._userAssignable;
			this._categoryId = A_1.categoryId;
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x0001AEFE File Offset: 0x000190FE
		public InputAction Clone()
		{
			return new InputAction(this);
		}

		// Token: 0x0400082F RID: 2095
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int _id;

		// Token: 0x04000830 RID: 2096
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private string _name;

		// Token: 0x04000831 RID: 2097
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private InputActionType _type;

		// Token: 0x04000832 RID: 2098
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private string _descriptiveName;

		// Token: 0x04000833 RID: 2099
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private string _positiveDescriptiveName;

		// Token: 0x04000834 RID: 2100
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _negativeDescriptiveName;

		// Token: 0x04000835 RID: 2101
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int _behaviorId;

		// Token: 0x04000836 RID: 2102
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _userAssignable;

		// Token: 0x04000837 RID: 2103
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int _categoryId;

		// Token: 0x04000838 RID: 2104
		[NonSerialized]
		private string luTjnFypyrTwrRpOVfQQHXdFVxxO;

		// Token: 0x04000839 RID: 2105
		[NonSerialized]
		private string llWGosXhAzNnQwOOQTTYDdzMYhCh;
	}
}
