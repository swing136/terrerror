using System;
using System.Collections.Generic;
using rail;
using Terraria.Testing;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002D8 RID: 728
	public class WeGameP2PReader
	{
		// Token: 0x0600232F RID: 9007 RVA: 0x0053098C File Offset: 0x0052EB8C
		public void ClearUser(RailID id)
		{
			Dictionary<RailID, Queue<WeGameP2PReader.ReadResult>> pendingReadBuffers = this._pendingReadBuffers;
			lock (pendingReadBuffers)
			{
				this._deletionQueue.Enqueue(id);
			}
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x005309D4 File Offset: 0x0052EBD4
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

		// Token: 0x06002331 RID: 9009 RVA: 0x00530A4C File Offset: 0x0052EC4C
		public void SetReadEvent(WeGameP2PReader.OnReadEvent method)
		{
			this._readEvent = method;
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x00530A58 File Offset: 0x0052EC58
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

		// Token: 0x06002333 RID: 9011 RVA: 0x00530ABC File Offset: 0x0052ECBC
		private RailID GetLocalPeer()
		{
			return this._local_id;
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x00530AC4 File Offset: 0x0052ECC4
		public void SetLocalPeer(RailID rail_id)
		{
			if (this._local_id == null)
			{
				this._local_id = new RailID();
			}
			this._local_id.id_ = rail_id.id_;
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x00530AF0 File Offset: 0x0052ECF0
		private bool IsValid()
		{
			return this._local_id != null && this._local_id.IsValid();
		}

		// Token: 0x06002336 RID: 9014 RVA: 0x00530B10 File Offset: 0x0052ED10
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

		// Token: 0x06002337 RID: 9015 RVA: 0x00530CB0 File Offset: 0x0052EEB0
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

		// Token: 0x04001CF0 RID: 7408
		public object RailLock = new object();

		// Token: 0x04001CF1 RID: 7409
		private const int BUFFER_SIZE = 4096;

		// Token: 0x04001CF2 RID: 7410
		private Dictionary<RailID, Queue<WeGameP2PReader.ReadResult>> _pendingReadBuffers = new Dictionary<RailID, Queue<WeGameP2PReader.ReadResult>>();

		// Token: 0x04001CF3 RID: 7411
		private Queue<RailID> _deletionQueue = new Queue<RailID>();

		// Token: 0x04001CF4 RID: 7412
		private Queue<byte[]> _bufferPool = new Queue<byte[]>();

		// Token: 0x04001CF5 RID: 7413
		private WeGameP2PReader.OnReadEvent _readEvent;

		// Token: 0x04001CF6 RID: 7414
		private RailID _local_id;

		// Token: 0x020002D9 RID: 729
		public class ReadResult
		{
			// Token: 0x06002338 RID: 9016 RVA: 0x00530DAC File Offset: 0x0052EFAC
			public ReadResult(byte[] data, uint size)
			{
				this.Data = data;
				this.Size = size;
				this.Offset = 0U;
			}

			// Token: 0x04001CF7 RID: 7415
			public byte[] Data;

			// Token: 0x04001CF8 RID: 7416
			public uint Size;

			// Token: 0x04001CF9 RID: 7417
			public uint Offset;
		}

		// Token: 0x020002DA RID: 730
		// (Invoke) Token: 0x0600233A RID: 9018
		public delegate bool OnReadEvent(byte[] data, int size, RailID user);
	}
}
