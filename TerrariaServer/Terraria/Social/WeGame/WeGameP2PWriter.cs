using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using rail;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002DB RID: 731
	public class WeGameP2PWriter
	{
		// Token: 0x0600233E RID: 9022 RVA: 0x00530E00 File Offset: 0x0052F000
		public void QueueSend(RailID user, byte[] data, int length)
		{
			object @lock = this._lock;
			lock (@lock)
			{
				List<WeGameP2PWriter.WriteInformation> list;
				if (!this._pendingSendData.TryGetValue(user, out list))
				{
					list = (this._pendingSendData[user] = new List<WeGameP2PWriter.WriteInformation>());
				}
				int i = length;
				int num = 0;
				while (i > 0)
				{
					WeGameP2PWriter.WriteInformation writeInformation = list.LastOrDefault<WeGameP2PWriter.WriteInformation>();
					if (writeInformation == null || writeInformation.Size == writeInformation.Data.Length)
					{
						byte[] data2;
						if (!this._bufferPool.TryTake(out data2))
						{
							data2 = new byte[WeGameP2PWriter.BUFFER_SIZE];
						}
						writeInformation = new WeGameP2PWriter.WriteInformation(data2);
						list.Add(writeInformation);
					}
					int num2 = Math.Min(i, writeInformation.Data.Length - writeInformation.Size);
					Array.Copy(data, num, writeInformation.Data, writeInformation.Size, num2);
					writeInformation.Size += num2;
					i -= num2;
					num += num2;
				}
			}
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x00530F08 File Offset: 0x0052F108
		public void SetLocalPeer(RailID rail_id)
		{
			if (this._local_id == null)
			{
				this._local_id = new RailID();
			}
			this._local_id.id_ = rail_id.id_;
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x00530F34 File Offset: 0x0052F134
		private RailID GetLocalPeer()
		{
			return this._local_id;
		}

		// Token: 0x06002341 RID: 9025 RVA: 0x00530F3C File Offset: 0x0052F13C
		private bool IsValid()
		{
			return this._local_id != null && this._local_id.IsValid();
		}

		// Token: 0x06002342 RID: 9026 RVA: 0x00530F5C File Offset: 0x0052F15C
		public void SendAll()
		{
			if (!this.IsValid())
			{
				return;
			}
			object @lock = this._lock;
			lock (@lock)
			{
				Utils.Swap<Dictionary<RailID, List<WeGameP2PWriter.WriteInformation>>>(ref this._pendingSendData, ref this._pendingSendDataSwap);
			}
			foreach (KeyValuePair<RailID, List<WeGameP2PWriter.WriteInformation>> keyValuePair in this._pendingSendDataSwap)
			{
				foreach (WeGameP2PWriter.WriteInformation writeInformation in keyValuePair.Value)
				{
					bool flag2 = rail_api.RailFactory().RailNetworkHelper().SendData(this.GetLocalPeer(), keyValuePair.Key, writeInformation.Data, (uint)writeInformation.Size) == 0;
					this._bufferPool.Add(writeInformation.Data);
				}
				keyValuePair.Value.Clear();
			}
		}

		// Token: 0x04001CFA RID: 7418
		private static readonly int BUFFER_SIZE = 1024;

		// Token: 0x04001CFB RID: 7419
		private RailID _local_id;

		// Token: 0x04001CFC RID: 7420
		private Dictionary<RailID, List<WeGameP2PWriter.WriteInformation>> _pendingSendData = new Dictionary<RailID, List<WeGameP2PWriter.WriteInformation>>();

		// Token: 0x04001CFD RID: 7421
		private Dictionary<RailID, List<WeGameP2PWriter.WriteInformation>> _pendingSendDataSwap = new Dictionary<RailID, List<WeGameP2PWriter.WriteInformation>>();

		// Token: 0x04001CFE RID: 7422
		private ConcurrentBag<byte[]> _bufferPool = new ConcurrentBag<byte[]>();

		// Token: 0x04001CFF RID: 7423
		private object _lock = new object();

		// Token: 0x020002DC RID: 732
		public class WriteInformation
		{
			// Token: 0x06002344 RID: 9028 RVA: 0x00531088 File Offset: 0x0052F288
			public WriteInformation(byte[] data)
			{
				this.Data = data;
				this.Size = 0;
			}

			// Token: 0x04001D00 RID: 7424
			public byte[] Data;

			// Token: 0x04001D01 RID: 7425
			public int Size;
		}
	}
}
