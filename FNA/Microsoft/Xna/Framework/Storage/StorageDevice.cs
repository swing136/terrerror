using System;
using System.IO;
using System.Threading;

namespace Microsoft.Xna.Framework.Storage
{
	// Token: 0x0200003D RID: 61
	public sealed class StorageDevice
	{
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x0001F854 File Offset: 0x0001DA54
		public long FreeSpace
		{
			get
			{
				long result;
				try
				{
					if (StorageDevice.drive == null)
					{
						result = long.MaxValue;
					}
					else
					{
						result = StorageDevice.drive.AvailableFreeSpace;
					}
				}
				catch (Exception innerException)
				{
					throw new StorageDeviceNotConnectedException("The storage device bound to the container is not connected.", innerException);
				}
				return result;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x0001F8A0 File Offset: 0x0001DAA0
		public bool IsConnected
		{
			get
			{
				bool result;
				try
				{
					if (StorageDevice.drive == null)
					{
						result = true;
					}
					else
					{
						result = StorageDevice.drive.IsReady;
					}
				}
				catch
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x0001F8DC File Offset: 0x0001DADC
		public long TotalSpace
		{
			get
			{
				long result;
				try
				{
					if (StorageDevice.drive == null)
					{
						result = long.MaxValue;
					}
					else
					{
						result = StorageDevice.drive.TotalSize;
					}
				}
				catch (Exception innerException)
				{
					throw new StorageDeviceNotConnectedException("The storage device bound to the container is not connected.", innerException);
				}
				return result;
			}
		}

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000E6A RID: 3690 RVA: 0x0001F928 File Offset: 0x0001DB28
		// (remove) Token: 0x06000E6B RID: 3691 RVA: 0x0001F95C File Offset: 0x0001DB5C
		public static event EventHandler<EventArgs> DeviceChanged;

		// Token: 0x06000E6C RID: 3692 RVA: 0x0001F98F File Offset: 0x0001DB8F
		private void OnDeviceChanged()
		{
			if (StorageDevice.DeviceChanged != null)
			{
				StorageDevice.DeviceChanged(this, null);
			}
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x0001F9A4 File Offset: 0x0001DBA4
		internal StorageDevice(PlayerIndex? player)
		{
			this.devicePlayer = player;
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x0001F9B4 File Offset: 0x0001DBB4
		public IAsyncResult BeginOpenContainer(string displayName, AsyncCallback callback, object state)
		{
			IAsyncResult asyncResult = new StorageDevice.OpenContainerLie(state, displayName);
			if (callback != null)
			{
				callback(asyncResult);
			}
			return asyncResult;
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x0001F9D4 File Offset: 0x0001DBD4
		public StorageContainer EndOpenContainer(IAsyncResult result)
		{
			return new StorageContainer(this, (result as StorageDevice.OpenContainerLie).DisplayName, StorageDevice.storageRoot, this.devicePlayer);
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x0001F9F2 File Offset: 0x0001DBF2
		public static IAsyncResult BeginShowSelector(AsyncCallback callback, object state)
		{
			return StorageDevice.BeginShowSelector(0, 0, callback, state);
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x0001F9FD File Offset: 0x0001DBFD
		public static IAsyncResult BeginShowSelector(PlayerIndex player, AsyncCallback callback, object state)
		{
			return StorageDevice.BeginShowSelector(player, 0, 0, callback, state);
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x0001FA0C File Offset: 0x0001DC0C
		public static IAsyncResult BeginShowSelector(int sizeInBytes, int directoryCount, AsyncCallback callback, object state)
		{
			IAsyncResult asyncResult = new StorageDevice.ShowSelectorLie(state, null);
			if (callback != null)
			{
				callback(asyncResult);
			}
			return asyncResult;
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x0001FA34 File Offset: 0x0001DC34
		public static IAsyncResult BeginShowSelector(PlayerIndex player, int sizeInBytes, int directoryCount, AsyncCallback callback, object state)
		{
			IAsyncResult asyncResult = new StorageDevice.ShowSelectorLie(state, new PlayerIndex?(player));
			if (callback != null)
			{
				callback(asyncResult);
			}
			return asyncResult;
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x0001FA5A File Offset: 0x0001DC5A
		public static StorageDevice EndShowSelector(IAsyncResult result)
		{
			return new StorageDevice((result as StorageDevice.ShowSelectorLie).PlayerIndex);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x0001FA6C File Offset: 0x0001DC6C
		public void DeleteContainer(string titleName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x040005E3 RID: 1507
		private PlayerIndex? devicePlayer;

		// Token: 0x040005E4 RID: 1508
		private static readonly string storageRoot = FNAPlatform.GetStorageRoot();

		// Token: 0x040005E5 RID: 1509
		private static readonly DriveInfo drive = FNAPlatform.GetDriveInfo(StorageDevice.storageRoot);

		// Token: 0x0200039E RID: 926
		private class NotAsyncLie : IAsyncResult
		{
			// Token: 0x170003A3 RID: 931
			// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x00040433 File Offset: 0x0003E633
			// (set) Token: 0x06001AB8 RID: 6840 RVA: 0x0004043B File Offset: 0x0003E63B
			public object AsyncState { get; private set; }

			// Token: 0x170003A4 RID: 932
			// (get) Token: 0x06001AB9 RID: 6841 RVA: 0x00040444 File Offset: 0x0003E644
			public bool CompletedSynchronously
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170003A5 RID: 933
			// (get) Token: 0x06001ABA RID: 6842 RVA: 0x00040447 File Offset: 0x0003E647
			public bool IsCompleted
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170003A6 RID: 934
			// (get) Token: 0x06001ABB RID: 6843 RVA: 0x0004044A File Offset: 0x0003E64A
			// (set) Token: 0x06001ABC RID: 6844 RVA: 0x00040452 File Offset: 0x0003E652
			public WaitHandle AsyncWaitHandle { get; private set; }

			// Token: 0x06001ABD RID: 6845 RVA: 0x0004045B File Offset: 0x0003E65B
			public NotAsyncLie(object state)
			{
				this.AsyncState = state;
				this.AsyncWaitHandle = new ManualResetEvent(true);
			}
		}

		// Token: 0x0200039F RID: 927
		private class ShowSelectorLie : StorageDevice.NotAsyncLie
		{
			// Token: 0x06001ABE RID: 6846 RVA: 0x00040476 File Offset: 0x0003E676
			public ShowSelectorLie(object state, PlayerIndex? playerIndex) : base(state)
			{
				this.PlayerIndex = playerIndex;
			}

			// Token: 0x04001C3E RID: 7230
			public readonly PlayerIndex? PlayerIndex;
		}

		// Token: 0x020003A0 RID: 928
		private class OpenContainerLie : StorageDevice.NotAsyncLie
		{
			// Token: 0x06001ABF RID: 6847 RVA: 0x00040486 File Offset: 0x0003E686
			public OpenContainerLie(object state, string displayName) : base(state)
			{
				this.DisplayName = displayName;
			}

			// Token: 0x04001C3F RID: 7231
			public readonly string DisplayName;
		}
	}
}
