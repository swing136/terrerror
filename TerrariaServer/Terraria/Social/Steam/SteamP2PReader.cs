using System;
using System.Collections.Generic;
using Steamworks;
using Terraria.Testing;

namespace Terraria.Social.Steam
{
	// Token: 0x02000301 RID: 769
	public class SteamP2PReader
	{
		// Token: 0x06002421 RID: 9249 RVA: 0x00533F50 File Offset: 0x00532150
		public SteamP2PReader(int channel)
		{
			this._channel = channel;
		}

		// Token: 0x06002422 RID: 9250 RVA: 0x00533F8C File Offset: 0x0053218C
		public void ClearUser(CSteamID id)
		{
			Dictionary<CSteamID, Queue<SteamP2PReader.ReadResult>> pendingReadBuffers = this._pendingReadBuffers;
			lock (pendingReadBuffers)
			{
				this._deletionQueue.Enqueue(id);
			}
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x00533FD4 File Offset: 0x005321D4
		public bool IsDataAvailable(CSteamID id)
		{
			Dictionary<CSteamID, Queue<SteamP2PReader.ReadResult>> pendingReadBuffers = this._pendingReadBuffers;
			bool result;
			lock (pendingReadBuffers)
			{
				if (!this._pendingReadBuffers.ContainsKey(id))
				{
					result = false;
				}
				else
				{
					Queue<SteamP2PReader.ReadResult> queue = this._pendingReadBuffers[id];
					if (queue.Count == 0 || queue.Peek().Size == 0U)
					{
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x0053404C File Offset: 0x0053224C
		public void SetReadEvent(SteamP2PReader.OnReadEvent method)
		{
			this._readEvent = method;
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x00534058 File Offset: 0x00532258
		private bool IsPacketAvailable(out uint size)
		{
			object steamLock = this.SteamLock;
			bool result;
			lock (steamLock)
			{
				result = SteamNetworking.IsP2PPacketAvailable(ref size, this._channel);
			}
			return result;
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x005340A0 File Offset: 0x005322A0
		public void ReadTick()
		{
			Dictionary<CSteamID, Queue<SteamP2PReader.ReadResult>> pendingReadBuffers = this._pendingReadBuffers;
			lock (pendingReadBuffers)
			{
				while (this._deletionQueue.Count > 0)
				{
					this._pendingReadBuffers.Remove(this._deletionQueue.Dequeue());
				}
				uint num;
				while (this.IsPacketAvailable(out num))
				{
					Invariant.Assert<uint, int>(num <= 4096U, "SteamP2PReader packet length {0} exceeds BUFFER_SIZE {1}", num, 4096);
					byte[] array = (this._bufferPool.Count == 0) ? new byte[4096] : this._bufferPool.Dequeue();
					object steamLock = this.SteamLock;
					uint num2;
					CSteamID csteamID;
					bool flag3;
					lock (steamLock)
					{
						flag3 = SteamNetworking.ReadP2PPacket(array, (uint)array.Length, ref num2, ref csteamID, this._channel);
					}
					if (flag3)
					{
						if (this._readEvent == null || this._readEvent(array, (int)num2, csteamID))
						{
							if (!this._pendingReadBuffers.ContainsKey(csteamID))
							{
								this._pendingReadBuffers[csteamID] = new Queue<SteamP2PReader.ReadResult>();
							}
							Invariant.Assert(num2 < 4096U, "Bytes read cannot exceed buffer size");
							this._pendingReadBuffers[csteamID].Enqueue(new SteamP2PReader.ReadResult(array, num2));
						}
						else
						{
							this._bufferPool.Enqueue(array);
						}
					}
				}
			}
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x00534228 File Offset: 0x00532428
		public int Receive(CSteamID user, byte[] buffer, int bufferOffset, int bufferSize)
		{
			uint num = 0U;
			Dictionary<CSteamID, Queue<SteamP2PReader.ReadResult>> pendingReadBuffers = this._pendingReadBuffers;
			lock (pendingReadBuffers)
			{
				if (!this._pendingReadBuffers.ContainsKey(user))
				{
					return 0;
				}
				Queue<SteamP2PReader.ReadResult> queue = this._pendingReadBuffers[user];
				while (queue.Count > 0)
				{
					SteamP2PReader.ReadResult readResult = queue.Peek();
					uint num2 = Math.Min((uint)(bufferSize - (int)num), readResult.Size - readResult.Offset);
					if (num2 == 0U)
					{
						return (int)num;
					}
					Array.Copy(readResult.Data, (long)((ulong)readResult.Offset), buffer, (long)bufferOffset + (long)((ulong)num), (long)((ulong)num2));
					if (num2 == readResult.Size - readResult.Offset)
					{
						this._bufferPool.Enqueue(queue.Dequeue().Data);
					}
					else
					{
						readResult.Offset += num2;
					}
					num += num2;
				}
			}
			return (int)num;
		}

		// Token: 0x04001D71 RID: 7537
		public object SteamLock = new object();

		// Token: 0x04001D72 RID: 7538
		private const int BUFFER_SIZE = 4096;

		// Token: 0x04001D73 RID: 7539
		private Dictionary<CSteamID, Queue<SteamP2PReader.ReadResult>> _pendingReadBuffers = new Dictionary<CSteamID, Queue<SteamP2PReader.ReadResult>>();

		// Token: 0x04001D74 RID: 7540
		private Queue<CSteamID> _deletionQueue = new Queue<CSteamID>();

		// Token: 0x04001D75 RID: 7541
		private Queue<byte[]> _bufferPool = new Queue<byte[]>();

		// Token: 0x04001D76 RID: 7542
		private int _channel;

		// Token: 0x04001D77 RID: 7543
		private SteamP2PReader.OnReadEvent _readEvent;

		// Token: 0x02000302 RID: 770
		public class ReadResult
		{
			// Token: 0x06002428 RID: 9256 RVA: 0x00534324 File Offset: 0x00532524
			public ReadResult(byte[] data, uint size)
			{
				this.Data = data;
				this.Size = size;
				this.Offset = 0U;
			}

			// Token: 0x04001D78 RID: 7544
			public byte[] Data;

			// Token: 0x04001D79 RID: 7545
			public uint Size;

			// Token: 0x04001D7A RID: 7546
			public uint Offset;
		}

		// Token: 0x02000303 RID: 771
		// (Invoke) Token: 0x0600242A RID: 9258
		public delegate bool OnReadEvent(byte[] data, int size, CSteamID user);
	}
}
