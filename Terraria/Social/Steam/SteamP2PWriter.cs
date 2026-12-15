using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Steamworks;

namespace Terraria.Social.Steam
{
	// Token: 0x02000357 RID: 855
	public class SteamP2PWriter
	{
		// Token: 0x060027E1 RID: 10209 RVA: 0x0055BA05 File Offset: 0x00559C05
		public SteamP2PWriter(int channel)
		{
			this._channel = channel;
		}

		// Token: 0x060027E2 RID: 10210 RVA: 0x0055BA40 File Offset: 0x00559C40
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

		// Token: 0x060027E3 RID: 10211 RVA: 0x0055BB48 File Offset: 0x00559D48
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

		// Token: 0x04001FEE RID: 8174
		private static readonly int BUFFER_SIZE = 1024;

		// Token: 0x04001FEF RID: 8175
		private Dictionary<CSteamID, List<SteamP2PWriter.WriteInformation>> _pendingSendData = new Dictionary<CSteamID, List<SteamP2PWriter.WriteInformation>>();

		// Token: 0x04001FF0 RID: 8176
		private Dictionary<CSteamID, List<SteamP2PWriter.WriteInformation>> _pendingSendDataSwap = new Dictionary<CSteamID, List<SteamP2PWriter.WriteInformation>>();

		// Token: 0x04001FF1 RID: 8177
		private ConcurrentBag<byte[]> _bufferPool = new ConcurrentBag<byte[]>();

		// Token: 0x04001FF2 RID: 8178
		private int _channel;

		// Token: 0x04001FF3 RID: 8179
		private object _lock = new object();

		// Token: 0x02000358 RID: 856
		public class WriteInformation
		{
			// Token: 0x060027E5 RID: 10213 RVA: 0x0055BC5C File Offset: 0x00559E5C
			public WriteInformation(byte[] data)
			{
				this.Data = data;
				this.Size = 0;
			}

			// Token: 0x04001FF4 RID: 8180
			public byte[] Data;

			// Token: 0x04001FF5 RID: 8181
			public int Size;
		}
	}
}
