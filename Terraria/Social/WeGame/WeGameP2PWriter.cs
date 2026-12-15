using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using rail;

namespace Terraria.Social.WeGame
{
	// Token: 0x0200032E RID: 814
	public class WeGameP2PWriter
	{
		// Token: 0x060026F2 RID: 9970 RVA: 0x005584C4 File Offset: 0x005566C4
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

		// Token: 0x060026F3 RID: 9971 RVA: 0x005585CC File Offset: 0x005567CC
		public void SetLocalPeer(RailID rail_id)
		{
			if (this._local_id == null)
			{
				this._local_id = new RailID();
			}
			this._local_id.id_ = rail_id.id_;
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x005585F8 File Offset: 0x005567F8
		private RailID GetLocalPeer()
		{
			return this._local_id;
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x00558600 File Offset: 0x00556800
		private bool IsValid()
		{
			return this._local_id != null && this._local_id.IsValid();
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x00558620 File Offset: 0x00556820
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

		// Token: 0x04001F6D RID: 8045
		private static readonly int BUFFER_SIZE = 1024;

		// Token: 0x04001F6E RID: 8046
		private RailID _local_id;

		// Token: 0x04001F6F RID: 8047
		private Dictionary<RailID, List<WeGameP2PWriter.WriteInformation>> _pendingSendData = new Dictionary<RailID, List<WeGameP2PWriter.WriteInformation>>();

		// Token: 0x04001F70 RID: 8048
		private Dictionary<RailID, List<WeGameP2PWriter.WriteInformation>> _pendingSendDataSwap = new Dictionary<RailID, List<WeGameP2PWriter.WriteInformation>>();

		// Token: 0x04001F71 RID: 8049
		private ConcurrentBag<byte[]> _bufferPool = new ConcurrentBag<byte[]>();

		// Token: 0x04001F72 RID: 8050
		private object _lock = new object();

		// Token: 0x0200032F RID: 815
		public class WriteInformation
		{
			// Token: 0x060026F8 RID: 9976 RVA: 0x0055874C File Offset: 0x0055694C
			public WriteInformation(byte[] data)
			{
				this.Data = data;
				this.Size = 0;
			}

			// Token: 0x04001F73 RID: 8051
			public byte[] Data;

			// Token: 0x04001F74 RID: 8052
			public int Size;
		}
	}
}
