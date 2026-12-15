using System;
using System.Collections.Generic;
using rail;
using Terraria.Testing;

namespace Terraria.Social.WeGame
{
	// Token: 0x0200032B RID: 811
	public class WeGameP2PReader
	{
		// Token: 0x060026E3 RID: 9955 RVA: 0x00558050 File Offset: 0x00556250
		public void ClearUser(RailID id)
		{
			Dictionary<RailID, Queue<WeGameP2PReader.ReadResult>> pendingReadBuffers = this._pendingReadBuffers;
			lock (pendingReadBuffers)
			{
				this._deletionQueue.Enqueue(id);
			}
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x00558098 File Offset: 0x00556298
		public bool IsDataAvailable(RailID id)
		{
			Dictionary<RailID, Queue<WeGameP2PReader.ReadResult>> pendingReadBuffers = this._pendingReadBuffers;
			bool result;
			lock (pendingReadBuffers)
			{
				if (!this._pendingReadBuffers.ContainsKey(id))
				{
					result = false;
				}
				else
				{
					Queue<WeGameP2PReader.ReadResult> queue = this._pendingReadBuffers[id];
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

		// Token: 0x060026E5 RID: 9957 RVA: 0x00558110 File Offset: 0x00556310
		public void SetReadEvent(WeGameP2PReader.OnReadEvent method)
		{
			this._readEvent = method;
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x0055811C File Offset: 0x0055631C
		private bool IsPacketAvailable(out uint size)
		{
			object railLock = this.RailLock;
			bool result;
			lock (railLock)
			{
				result = rail_api.RailFactory().RailNetworkHelper().IsDataReady(new RailID
				{
					id_ = this.GetLocalPeer().id_
				}, ref size);
			}
			return result;
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x00558180 File Offset: 0x00556380
		private RailID GetLocalPeer()
		{
			return this._local_id;
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x00558188 File Offset: 0x00556388
		public void SetLocalPeer(RailID rail_id)
		{
			if (this._local_id == null)
			{
				this._local_id = new RailID();
			}
			this._local_id.id_ = rail_id.id_;
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x005581B4 File Offset: 0x005563B4
		private bool IsValid()
		{
			return this._local_id != null && this._local_id.IsValid();
		}

		// Token: 0x060026EA RID: 9962 RVA: 0x005581D4 File Offset: 0x005563D4
		public void ReadTick()
		{
			if (!this.IsValid())
			{
				return;
			}
			Dictionary<RailID, Queue<WeGameP2PReader.ReadResult>> pendingReadBuffers = this._pendingReadBuffers;
			lock (pendingReadBuffers)
			{
				while (this._deletionQueue.Count > 0)
				{
					this._pendingReadBuffers.Remove(this._deletionQueue.Dequeue());
				}
				uint num;
				while (this.IsPacketAvailable(out num))
				{
					Invariant.Assert<uint, int>(num <= 4096U, "WeGameP2PReader packet length {0} exceeds BUFFER_SIZE {1}", num, 4096);
					byte[] array = (this._bufferPool.Count == 0) ? new byte[4096] : this._bufferPool.Dequeue();
					RailID railID = new RailID();
					object railLock = this.RailLock;
					bool flag3;
					lock (railLock)
					{
						flag3 = (rail_api.RailFactory().RailNetworkHelper().ReadData(this.GetLocalPeer(), railID, array, num) == 0);
					}
					if (flag3)
					{
						if (this._readEvent == null || this._readEvent(array, (int)num, railID))
						{
							if (!this._pendingReadBuffers.ContainsKey(railID))
							{
								this._pendingReadBuffers[railID] = new Queue<WeGameP2PReader.ReadResult>();
							}
							Invariant.Assert(num < 4096U, "Bytes read cannot exceed buffer size");
							this._pendingReadBuffers[railID].Enqueue(new WeGameP2PReader.ReadResult(array, num));
						}
						else
						{
							this._bufferPool.Enqueue(array);
						}
					}
				}
			}
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x00558374 File Offset: 0x00556574
		public int Receive(RailID user, byte[] buffer, int bufferOffset, int bufferSize)
		{
			uint num = 0U;
			Dictionary<RailID, Queue<WeGameP2PReader.ReadResult>> pendingReadBuffers = this._pendingReadBuffers;
			lock (pendingReadBuffers)
			{
				if (!this._pendingReadBuffers.ContainsKey(user))
				{
					return 0;
				}
				Queue<WeGameP2PReader.ReadResult> queue = this._pendingReadBuffers[user];
				while (queue.Count > 0)
				{
					WeGameP2PReader.ReadResult readResult = queue.Peek();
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

		// Token: 0x04001F63 RID: 8035
		public object RailLock = new object();

		// Token: 0x04001F64 RID: 8036
		private const int BUFFER_SIZE = 4096;

		// Token: 0x04001F65 RID: 8037
		private Dictionary<RailID, Queue<WeGameP2PReader.ReadResult>> _pendingReadBuffers = new Dictionary<RailID, Queue<WeGameP2PReader.ReadResult>>();

		// Token: 0x04001F66 RID: 8038
		private Queue<RailID> _deletionQueue = new Queue<RailID>();

		// Token: 0x04001F67 RID: 8039
		private Queue<byte[]> _bufferPool = new Queue<byte[]>();

		// Token: 0x04001F68 RID: 8040
		private WeGameP2PReader.OnReadEvent _readEvent;

		// Token: 0x04001F69 RID: 8041
		private RailID _local_id;

		// Token: 0x0200032C RID: 812
		public class ReadResult
		{
			// Token: 0x060026EC RID: 9964 RVA: 0x00558470 File Offset: 0x00556670
			public ReadResult(byte[] data, uint size)
			{
				this.Data = data;
				this.Size = size;
				this.Offset = 0U;
			}

			// Token: 0x04001F6A RID: 8042
			public byte[] Data;

			// Token: 0x04001F6B RID: 8043
			public uint Size;

			// Token: 0x04001F6C RID: 8044
			public uint Offset;
		}

		// Token: 0x0200032D RID: 813
		// (Invoke) Token: 0x060026EE RID: 9966
		public delegate bool OnReadEvent(byte[] data, int size, RailID user);
	}
}
