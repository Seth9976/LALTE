using System;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using UnityEngine;

namespace Rewired.ComponentControls.Data
{
	// Token: 0x02000432 RID: 1074
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Serializable]
	public sealed class CustomControllerSelector
	{
		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06002A7E RID: 10878 RVA: 0x0002EDCA File Offset: 0x0002CFCA
		// (set) Token: 0x06002A7F RID: 10879 RVA: 0x0002EDD2 File Offset: 0x0002CFD2
		public bool findUsingSourceId
		{
			get
			{
				return this._findUsingSourceId;
			}
			set
			{
				if (this._findUsingSourceId == value)
				{
					return;
				}
				this._findUsingSourceId = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06002A80 RID: 10880 RVA: 0x0002EDEB File Offset: 0x0002CFEB
		// (set) Token: 0x06002A81 RID: 10881 RVA: 0x0002EDF3 File Offset: 0x0002CFF3
		public int sourceId
		{
			get
			{
				return this._sourceId;
			}
			set
			{
				value = MathTools.Max(0, value);
				if (this._sourceId == value)
				{
					return;
				}
				this._sourceId = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06002A82 RID: 10882 RVA: 0x0002EE15 File Offset: 0x0002D015
		// (set) Token: 0x06002A83 RID: 10883 RVA: 0x0002EE1D File Offset: 0x0002D01D
		public bool findUsingTag
		{
			get
			{
				return this._findUsingTag;
			}
			set
			{
				if (this._findUsingTag == value)
				{
					return;
				}
				this._findUsingTag = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06002A84 RID: 10884 RVA: 0x0002EE36 File Offset: 0x0002D036
		// (set) Token: 0x06002A85 RID: 10885 RVA: 0x0002EE3E File Offset: 0x0002D03E
		public string tag
		{
			get
			{
				return this._tag;
			}
			set
			{
				if (this._tag == value)
				{
					return;
				}
				this._tag = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06002A86 RID: 10886 RVA: 0x0002EE5C File Offset: 0x0002D05C
		// (set) Token: 0x06002A87 RID: 10887 RVA: 0x0002EE64 File Offset: 0x0002D064
		public bool findInPlayer
		{
			get
			{
				return this._findInPlayer;
			}
			set
			{
				if (this._findInPlayer == value)
				{
					return;
				}
				this._findInPlayer = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06002A88 RID: 10888 RVA: 0x0002EE7D File Offset: 0x0002D07D
		// (set) Token: 0x06002A89 RID: 10889 RVA: 0x0002EE85 File Offset: 0x0002D085
		public int playerId
		{
			get
			{
				return this._playerId;
			}
			set
			{
				if (this._playerId == value)
				{
					return;
				}
				this._playerId = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x000A7FE8 File Offset: 0x000A61E8
		internal CustomController GetCustomController()
		{
			if (!ReInput.isReady)
			{
				return null;
			}
			if (this.findInPlayer && ReInput.players.GetPlayer(this.playerId) == null)
			{
				Logger.LogError("Invalid playerId " + this.playerId.ToString());
				return null;
			}
			for (int i = 0; i < ReInput.controllers.customControllerCount; i++)
			{
				CustomController customController = ReInput.controllers.CustomControllers[i];
				if ((!this.findUsingSourceId || customController.sourceControllerId == this.sourceId) && (!this.findUsingTag || !(customController.tag != this.tag)) && (!this.findInPlayer || ReInput.controllers.IsControllerAssignedToPlayer(customController.type, customController.id, this.playerId)))
				{
					return customController;
				}
			}
			return null;
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x00011D31 File Offset: 0x0000FF31
		private void YngCBAaNfZjTnyNlzZFwpadhnERSA()
		{
		}

		// Token: 0x04001A32 RID: 6706
		[CustomObfuscation(rename = false)]
		[Tooltip("If true, the Custom Controller will be searched for by its source controller id. This can be used with Find in Player and/or Find Using Tag to further refine the search parameters.")]
		[SerializeField]
		private bool _findUsingSourceId = true;

		// Token: 0x04001A33 RID: 6707
		[FieldRange(0, 2147483647)]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("The source id of the Custom Controller. This is used to find the Custom Controller if Find Using Source Id is True.")]
		private int _sourceId;

		// Token: 0x04001A34 RID: 6708
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("If true, the Custom Controller will be found using the tag specified here. This can be used with Find in Player and/or Find Using Source Id to further refine the search parameters.")]
		private bool _findUsingTag;

		// Token: 0x04001A35 RID: 6709
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("The tag on the Custom Controller you wish to use. This is used to find the Custom Controller.")]
		private string _tag;

		// Token: 0x04001A36 RID: 6710
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If true, the Custom Controller will be searched for in the Player specified in the Player Id field. This can be used with Find Using Source Id and/or Find Using Tag to further refine the search parameters.")]
		private bool _findInPlayer;

		// Token: 0x04001A37 RID: 6711
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The Player Id of the Player that owns the Custom Controller.")]
		private int _playerId;
	}
}
