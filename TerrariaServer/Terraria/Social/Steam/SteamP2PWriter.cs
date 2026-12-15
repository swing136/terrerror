using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Steamworks;

namespace Terraria.Social.Steam
{
	// Token: 0x02000304 RID: 772
	public class SteamP2PWriter
	{
		// Token: 0x0600242D RID: 9261 RVA: 0x00534341 File Offset: 0x00532541
		public SteamP2PWriter(int channel)
		{
			this._channel = channel;
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x0053437C File Offset: 0x0053257C
		public void QueueSend(CSteamID user, byte[] data, int length)
		{
			object @lock = this._lock;
			lock (@lock)
			{
				List<SteamP2PWriter.WriteInformation> list;
				if (!this._pendingSendData.TryGetValue(user, out list))
				{
					list = (this._pendingSendData[user] = new List<SteamP2PWriter.WriteInformation>());
				}
				int i = length;
				int num = 0;
				while (i > 0)
				{
					SteamP2PWriter.WriteInformation writeInformation = list.LastOrDefault<SteamP2PWriter.WriteInformation>();
					if (writeInformation == null || writeInformation.Size == writeInformation.Data.Length)
					{
						byte[] data2;
						if (!this._bufferPool.TryTake(out data2))
						{
							data2 = new byte[SteamP2PWriter.BUFFER_SIZE];
						}
						writeInformation = new SteamP2PWriter.WriteInformation(data2);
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

		// Token: 0x0600242F RID: 9263 RVA: 0x00534484 File Offset: 0x00532684
		public void SendAll()
		{
			object @lock = this._lock;
			lock (@lock)
			{
				Utils.Swap<Dictionary<CSteamID, List<SteamP2PWriter.WriteInformation>>>(ref this._pendingSendData, ref this._pendingSendDataSwap);
			}
			foreach (KeyValuePair<CSteamID, List<SteamP2PWriter.WriteInformation>> keyValuePair in this._pendingSendDataSwap)
			{
				foreach (SteamP2PWriter.WriteInformation writeInformation in keyValuePair.Value)
				{
					SteamNetworking.SendP2PPacket(keyValuePair.Key, writeInformation.Data, (uint)writeInformation.Size, 2, this._channel);
					this._bufferPool.Add(writeInformation.Data);
				}
				keyValuePair.Value.Clear();
			}
		}

		// Token: 0x04001D7B RID: 7547
		private static readonly int BUFFER_SIZE = 1024;

		// Token: 0x04001D7C RID: 7548
		private Dictionary<CSteamID, List<SteamP2PWriter.WriteInformation>> _pendingSendData = new Dictionary<CSteamID, List<SteamP2PWriter.WriteInformation>>();

		// Token: 0x04001D7D RID: 7549
		private Dictionary<CSteamID, List<SteamP2PWriter.WriteInformation>> _pendingSendDataSwap = new Dictionary<CSteamID, List<SteamP2PWriter.WriteInformation>>();

		// Token: 0x04001D7E RID: 7550
		private ConcurrentBag<byte[]> _bufferPool = new ConcurrentBag<byte[]>();

		// Token: 0x04001D7F RID: 7551
		private int _channel;

		// Token: 0x04001D80 RID: 7552
		private object _lock = new object();

		// Token: 0x02000305 RID: 773
		public class WriteInformation
		{
			// Token: 0x06002431 RID: 9265 RVA: 0x00534598 File Offset: 0x00532798
			public WriteInformation(byte[] data)
			{
				this.Data = data;
				this.Size = 0;
			}

			// Token: 0x04001D81 RID: 7553
			public byte[] Data;

			// Token: 0x04001D82 RID: 7554
			public int Size;
		}
	}
}
