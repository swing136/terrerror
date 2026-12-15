using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using Terraria.Testing;

namespace Terraria.Net.Sockets
{
	// Token: 0x02000370 RID: 880
	public class DebugNetworkStream
	{
		// Token: 0x0600272B RID: 10027 RVA: 0x0054212C File Offset: 0x0054032C
		public DebugNetworkStream(NetworkStream stream)
		{
			this._stream = stream;
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600272C RID: 10028 RVA: 0x0054215C File Offset: 0x0054035C
		public bool DataAvailable
		{
			get
			{
				Queue<DebugNetworkStream.Packet> incomingQueue = this._incomingQueue;
				bool result;
				lock (incomingQueue)
				{
					if (this._incomingQueue.Count > 0)
					{
						result = this._incomingQueue.Peek().IsReady();
					}
					else if (this._readMode == DebugNetworkStream.ReadMode.None)
					{
						result = this._stream.DataAvailable;
					}
					else
					{
						result = false;
					}
				}
				return result;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600272D RID: 10029 RVA: 0x005421D0 File Offset: 0x005403D0
		public bool HasBufferedData
		{
			get
			{
				Queue<DebugNetworkStream.Packet> incomingQueue = this._incomingQueue;
				bool result;
				lock (incomingQueue)
				{
					result = (this._incomingQueue.Count > 0 || this._stream.DataAvailable);
				}
				return result;
			}
		}

		// Token: 0x0600272E RID: 10030 RVA: 0x00542228 File Offset: 0x00540428
		public void BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (this._closed)
			{
				throw new ObjectDisposedException("NetworkStream");
			}
			if (this._writeException != null)
			{
				throw this._writeException;
			}
			Queue<DebugNetworkStream.Packet> outgoingQueue = this._outgoingQueue;
			lock (outgoingQueue)
			{
				if (DebugNetworkStream.Latency == 0U && this._outgoingQueue.Count == 0)
				{
					goto IL_7D;
				}
				this._outgoingQueue.Enqueue(DebugNetworkStream.Packet.CopyOfSlice(buffer, offset, count));
			}
			callback(new DebugNetworkStream.CompletedAsyncResult
			{
				AsyncState = state
			});
			return;
			IL_7D:
			this._stream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x0600272F RID: 10031 RVA: 0x005422D8 File Offset: 0x005404D8
		public void EndWrite(IAsyncResult result)
		{
			if (result is DebugNetworkStream.CompletedAsyncResult)
			{
				return;
			}
			this._stream.EndWrite(result);
		}

		// Token: 0x06002730 RID: 10032 RVA: 0x005422F0 File Offset: 0x005404F0
		public void BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (this._closed)
			{
				throw new ObjectDisposedException("NetworkStream");
			}
			if (this._readException != null)
			{
				throw this._readException;
			}
			this._beginReadBuf = new ArraySegment<byte>(buffer, offset, count);
			Queue<DebugNetworkStream.Packet> incomingQueue = this._incomingQueue;
			int num;
			lock (incomingQueue)
			{
				while (this._readMode == DebugNetworkStream.ReadMode.Buffered && this._incomingQueue.Count == 0)
				{
					Monitor.Exit(this._incomingQueue);
					Thread.Sleep(1);
					Monitor.Enter(this._incomingQueue);
					if (this._readException != null)
					{
						throw this._readException;
					}
				}
				if (this._readMode == DebugNetworkStream.ReadMode.None && this._incomingQueue.Count == 0)
				{
					this._readMode = DebugNetworkStream.ReadMode.Direct;
					goto IL_1E3;
				}
				num = 0;
				while (count > 0 && this._incomingQueue.Count > 0 && this._incomingQueue.Peek().IsReady())
				{
					DebugNetworkStream.Packet packet = this._incomingQueue.Peek();
					if (packet.Data.Count == 0)
					{
						break;
					}
					int num2 = Math.Min(packet.Data.Count, count);
					Array.Copy(packet.Data.Array, packet.Data.Offset, buffer, offset, num2);
					offset += num2;
					count -= num2;
					num += num2;
					if (num2 == packet.Data.Count)
					{
						this._incomingQueue.Dequeue();
					}
					else
					{
						packet.Data = new ArraySegment<byte>(packet.Data.Array, packet.Data.Offset + num2, packet.Data.Count - num2);
					}
				}
				Invariant.Assert(num > 0 || (this._incomingQueue.Count == 1 && this._incomingQueue.Peek().Data.Count == 0), "Read bytes > 0 || EOS");
			}
			callback(new DebugNetworkStream.CompletedAsyncResult
			{
				AsyncState = state,
				Read = num
			});
			return;
			IL_1E3:
			this._stream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06002731 RID: 10033 RVA: 0x00542510 File Offset: 0x00540710
		public int EndRead(IAsyncResult result)
		{
			if (result is DebugNetworkStream.CompletedAsyncResult)
			{
				return ((DebugNetworkStream.CompletedAsyncResult)result).Read;
			}
			Invariant.Assert(this._readMode == DebugNetworkStream.ReadMode.Direct, "DebugNetworkSteam.EndRead, _readMode != Direct");
			this._readMode = DebugNetworkStream.ReadMode.None;
			return this._stream.EndRead(result);
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x0054254C File Offset: 0x0054074C
		public void Close()
		{
			this._closed = true;
			try
			{
				if (this._logWriter != null)
				{
					BinaryWriter logWriter = this._logWriter;
					lock (logWriter)
					{
						this._logWriter.Close();
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06002733 RID: 10035 RVA: 0x005425B4 File Offset: 0x005407B4
		private void Run()
		{
			byte[] array = null;
			while (!this._closed)
			{
				Queue<DebugNetworkStream.Packet> obj = this._outgoingQueue;
				lock (obj)
				{
					while (this._writeException == null && this._outgoingQueue.Count > 0 && this._outgoingQueue.Peek().IsReady())
					{
						this.BeginBufferedWrite(this._outgoingQueue.Dequeue());
					}
				}
				obj = this._incomingQueue;
				lock (obj)
				{
					if (this._readMode == DebugNetworkStream.ReadMode.None && DebugNetworkStream.Latency > 0U)
					{
						this._readMode = DebugNetworkStream.ReadMode.Buffered;
						if (array == null)
						{
							array = new byte[65536];
						}
						this.BeginBufferedRead(array);
					}
				}
				Thread.Sleep(1);
			}
		}

		// Token: 0x06002734 RID: 10036 RVA: 0x00542698 File Offset: 0x00540898
		private void BeginBufferedWrite(DebugNetworkStream.Packet packet)
		{
			try
			{
				this._stream.BeginWrite(packet.Data.Array, packet.Data.Offset, packet.Data.Count, new AsyncCallback(this.BufferedWriteCallback), null);
			}
			catch (Exception writeException)
			{
				this._writeException = writeException;
			}
		}

		// Token: 0x06002735 RID: 10037 RVA: 0x005426FC File Offset: 0x005408FC
		private void BufferedWriteCallback(IAsyncResult result)
		{
			try
			{
				this._stream.EndWrite(result);
			}
			catch (Exception writeException)
			{
				this._writeException = writeException;
			}
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x00542734 File Offset: 0x00540934
		private void BeginBufferedRead(byte[] buffer)
		{
			try
			{
				this._stream.BeginRead(buffer, 0, buffer.Length, new AsyncCallback(this.BufferedReadCallback), buffer);
			}
			catch (Exception readException)
			{
				this._readException = readException;
			}
		}

		// Token: 0x06002737 RID: 10039 RVA: 0x0054277C File Offset: 0x0054097C
		private void BufferedReadCallback(IAsyncResult result)
		{
			int num;
			try
			{
				num = this._stream.EndRead(result);
			}
			catch (Exception readException)
			{
				this._readException = readException;
				return;
			}
			Queue<DebugNetworkStream.Packet> incomingQueue = this._incomingQueue;
			lock (incomingQueue)
			{
				byte[] buffer = (byte[])result.AsyncState;
				this._incomingQueue.Enqueue(DebugNetworkStream.Packet.CopyOfSlice(buffer, 0, num));
				if (num != 0)
				{
					if (DebugNetworkStream.Latency == 0U)
					{
						this._readMode = DebugNetworkStream.ReadMode.None;
					}
					else
					{
						this.BeginBufferedRead(buffer);
					}
				}
			}
		}

		// Token: 0x04001F24 RID: 7972
		public static uint Latency;

		// Token: 0x04001F25 RID: 7973
		private readonly NetworkStream _stream;

		// Token: 0x04001F26 RID: 7974
		private Queue<DebugNetworkStream.Packet> _outgoingQueue = new Queue<DebugNetworkStream.Packet>();

		// Token: 0x04001F27 RID: 7975
		private Queue<DebugNetworkStream.Packet> _incomingQueue = new Queue<DebugNetworkStream.Packet>();

		// Token: 0x04001F28 RID: 7976
		private Exception _writeException;

		// Token: 0x04001F29 RID: 7977
		private Exception _readException;

		// Token: 0x04001F2A RID: 7978
		private DebugNetworkStream.ReadMode _readMode;

		// Token: 0x04001F2B RID: 7979
		private bool _closed;

		// Token: 0x04001F2C RID: 7980
		private long _startTicks = Stopwatch.GetTimestamp();

		// Token: 0x04001F2D RID: 7981
		private BinaryWriter _logWriter;

		// Token: 0x04001F2E RID: 7982
		private ArraySegment<byte> _beginReadBuf;

		// Token: 0x02000371 RID: 881
		private class Packet
		{
			// Token: 0x06002739 RID: 10041 RVA: 0x0054281C File Offset: 0x00540A1C
			public bool IsReady()
			{
				return this.BaseTimestamp + TimeSpan.FromMilliseconds(DebugNetworkStream.Latency) <= DateTime.Now;
			}

			// Token: 0x0600273A RID: 10042 RVA: 0x00542840 File Offset: 0x00540A40
			public static DebugNetworkStream.Packet CopyOfSlice(byte[] buffer, int offset, int count)
			{
				byte[] array = new byte[count];
				Array.Copy(buffer, offset, array, 0, count);
				return new DebugNetworkStream.Packet
				{
					BaseTimestamp = DateTime.Now,
					Data = new ArraySegment<byte>(array)
				};
			}

			// Token: 0x04001F2F RID: 7983
			public DateTime BaseTimestamp;

			// Token: 0x04001F30 RID: 7984
			public ArraySegment<byte> Data;
		}

		// Token: 0x02000372 RID: 882
		private class CompletedAsyncResult : IAsyncResult
		{
			// Token: 0x17000330 RID: 816
			// (get) Token: 0x0600273C RID: 10044 RVA: 0x0054287A File Offset: 0x00540A7A
			// (set) Token: 0x0600273D RID: 10045 RVA: 0x00542882 File Offset: 0x00540A82
			public object AsyncState { get; set; }

			// Token: 0x17000331 RID: 817
			// (get) Token: 0x0600273E RID: 10046 RVA: 0x0054288B File Offset: 0x00540A8B
			// (set) Token: 0x0600273F RID: 10047 RVA: 0x00542893 File Offset: 0x00540A93
			public int Read { get; set; }

			// Token: 0x17000332 RID: 818
			// (get) Token: 0x06002740 RID: 10048 RVA: 0x0012871C File Offset: 0x0012691C
			public bool IsCompleted
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000333 RID: 819
			// (get) Token: 0x06002741 RID: 10049 RVA: 0x0012871C File Offset: 0x0012691C
			public bool CompletedSynchronously
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000334 RID: 820
			// (get) Token: 0x06002742 RID: 10050 RVA: 0x0054289C File Offset: 0x00540A9C
			public WaitHandle AsyncWaitHandle
			{
				get
				{
					throw new NotImplementedException();
				}
			}
		}

		// Token: 0x02000373 RID: 883
		private enum ReadMode
		{
			// Token: 0x04001F34 RID: 7988
			None,
			// Token: 0x04001F35 RID: 7989
			Direct,
			// Token: 0x04001F36 RID: 7990
			Buffered
		}
	}
}
