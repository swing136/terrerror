using System;
using System.Collections.Generic;
using Steamworks;
using Terraria.Testing;

namespace Terraria.Social.Steam
{
	// Token: 0x02000354 RID: 852
	public class SteamP2PReader
	{
		// Token: 0x060027D5 RID: 10197 RVA: 0x0055B612 File Offset: 0x00559812
		public SteamP2PReader(int channel)
		{
			this._channel = channel;
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x0055B650 File Offset: 0x00559850
		public void ClearUser(CSteamID id)
		{
			Dictionary<CSteamID, Queue<SteamP2PReader.ReadResult>> pendingReadBuffers = this._pendingReadBuffers;
			lock (pendingReadBuffers)
			{
				this._deletionQueue.Enqueue(id);
			}
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x0055B698 File Offset: 0x00559898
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

		// Token: 0x060027D8 RID: 10200 RVA: 0x0055B710 File Offset: 0x00559910
		public void SetReadEvent(SteamP2PReader.OnReadEvent method)
		{
			this._readEvent = method;
		}

		// Token: 0x060027D9 RID: 10201 RVA: 0x0055B71C File Offset: 0x0055991C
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

		// Token: 0x060027DA RID: 10202 RVA: 0x0055B764 File Offset: 0x00559964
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

		// Token: 0x060027DB RID: 10203 RVA: 0x0055B8EC File Offset: 0x00559AEC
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

		// Token: 0x04001FE4 RID: 8164
		public object SteamLock = new object();

		// Token: 0x04001FE5 RID: 8165
		private const int BUFFER_SIZE = 4096;

		// Token: 0x04001FE6 RID: 8166
		private Dictionary<CSteamID, Queue<SteamP2PReader.ReadResult>> _pendingReadBuffers = new Dictionary<CSteamID, Queue<SteamP2PReader.ReadResult>>();

		// Token: 0x04001FE7 RID: 8167
		private Queue<CSteamID> _deletionQueue = new Queue<CSteamID>();

		// Token: 0x04001FE8 RID: 8168
		private Queue<byte[]> _bufferPool = new Queue<byte[]>();

		// Token: 0x04001FE9 RID: 8169
		private int _channel;

		// Token: 0x04001FEA RID: 8170
		private SteamP2PReader.OnReadEvent _readEvent;

		// Token: 0x02000355 RID: 853
		public class ReadResult
		{
			// Token: 0x060027DC RID: 10204 RVA: 0x0055B9E8 File Offset: 0x00559BE8
			public ReadResult(byte[] data, uint size)
			{
				this.Data = data;
				this.Size = size;
				this.Offset = 0U;
			}

			// Token: 0x04001FEB RID: 8171
			public byte[] Data;

			// Token: 0x04001FEC RID: 8172
			public uint Size;

			// Token: 0x04001FED RID: 8173
			public uint Offset;
		}

		// Token: 0x02000356 RID: 854
		// (Invoke) Token: 0x060027DE RID: 10206
		public delegate bool OnReadEvent(byte[] data, int size, CSteamID user);
	}
}
