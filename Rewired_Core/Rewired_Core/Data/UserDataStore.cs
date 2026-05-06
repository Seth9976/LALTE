using System;
using Rewired.Interfaces;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x020002A2 RID: 674
	[RequireComponent(typeof(InputManager_Base))]
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	public abstract class UserDataStore : MonoBehaviour, IUserDataStore, IControllerMapStore
	{
		// Token: 0x06001DB0 RID: 7600 RVA: 0x0002599F File Offset: 0x00023B9F
		private void OnDestroy()
		{
			if (!ReInput.isReady)
			{
				return;
			}
			ReInput.ControllerConnectedEvent -= new Action<ControllerStatusChangedEventArgs>(this.OnControllerConnected);
			ReInput.ControllerDisconnectedEvent -= new Action<ControllerStatusChangedEventArgs>(this.OnControllerDisconnected);
			ReInput.ControllerPreDisconnectEvent -= new Action<ControllerStatusChangedEventArgs>(this.OnControllerPreDisconnect);
		}

		// Token: 0x06001DB1 RID: 7601 RVA: 0x000259DF File Offset: 0x00023BDF
		internal void Initialize()
		{
			ReInput.ControllerConnectedEvent += new Action<ControllerStatusChangedEventArgs>(this.OnControllerConnected);
			ReInput.ControllerDisconnectedEvent += new Action<ControllerStatusChangedEventArgs>(this.OnControllerDisconnected);
			ReInput.ControllerPreDisconnectEvent += new Action<ControllerStatusChangedEventArgs>(this.OnControllerPreDisconnect);
			this.OnInitialize();
		}

		// Token: 0x06001DB2 RID: 7602
		public abstract void Load();

		// Token: 0x06001DB3 RID: 7603
		public abstract void LoadControllerData(int playerId, ControllerType controllerType, int controllerId);

		// Token: 0x06001DB4 RID: 7604
		public abstract void LoadControllerData(ControllerType controllerType, int controllerId);

		// Token: 0x06001DB5 RID: 7605
		public abstract void LoadPlayerData(int playerId);

		// Token: 0x06001DB6 RID: 7606
		public abstract void LoadInputBehavior(int playerId, int behaviorId);

		// Token: 0x06001DB7 RID: 7607
		public abstract void Save();

		// Token: 0x06001DB8 RID: 7608
		public abstract void SaveControllerData(int playerId, ControllerType controllerType, int controllerId);

		// Token: 0x06001DB9 RID: 7609
		public abstract void SaveControllerData(ControllerType controllerType, int controllerId);

		// Token: 0x06001DBA RID: 7610
		public abstract void SavePlayerData(int playerId);

		// Token: 0x06001DBB RID: 7611
		public abstract void SaveInputBehavior(int playerId, int behaviorId);

		// Token: 0x06001DBC RID: 7612 RVA: 0x00011D31 File Offset: 0x0000FF31
		public virtual void SaveControllerMap(int playerId, ControllerMap controllerMap)
		{
		}

		// Token: 0x06001DBD RID: 7613 RVA: 0x0001534B File Offset: 0x0001354B
		public virtual ControllerMap LoadControllerMap(int playerId, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId)
		{
			return null;
		}

		// Token: 0x06001DBE RID: 7614
		protected abstract void OnInitialize();

		// Token: 0x06001DBF RID: 7615
		protected abstract void OnControllerConnected(ControllerStatusChangedEventArgs args);

		// Token: 0x06001DC0 RID: 7616
		protected abstract void OnControllerDisconnected(ControllerStatusChangedEventArgs args);

		// Token: 0x06001DC1 RID: 7617 RVA: 0x00011D31 File Offset: 0x0000FF31
		[Obsolete("This method is deprecated and will be removed in a future version. Use OnControllerPreDisconnect instead.", false)]
		protected virtual void OnControllerPreDiscconnect(ControllerStatusChangedEventArgs args)
		{
		}

		// Token: 0x06001DC2 RID: 7618 RVA: 0x00025A1D File Offset: 0x00023C1D
		protected virtual void OnControllerPreDisconnect(ControllerStatusChangedEventArgs args)
		{
			this.OnControllerPreDiscconnect(args);
		}
	}
}
