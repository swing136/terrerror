using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using Terraria.Testing;

namespace Terraria.Net.Sockets
{
	// Token: 0x02000388 RID: 904
	public class DebugNetworkStream
	{
		// Token: 0x060028E8 RID: 10472 RVA: 0x0055DDC5 File Offset: 0x0055BFC5
		public DebugNetworkStream(NetworkStream stream)
		{
			this._stream = stream;
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060028E9 RID: 10473 RVA: 0x0055DDF8 File Offset: 0x0055BFF8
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

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x060028EA RID: 10474 RVA: 0x0055DE6C File Offset: 0x0055C06C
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

		// Token: 0x060028EB RID: 10475 RVA: 0x0055DEC4 File Offset: 0x0055C0C4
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

		// Token: 0x060028EC RID: 10476 RVA: 0x0055DF74 File Offset: 0x0055C174
		public void EndWrite(IAsyncResult result)
		{
			if (result is DebugNetworkStream.CompletedAsyncResult)
			{
				return;
			}
			this._stream.EndWrite(result);
		}

		// Token: 0x060028ED RID: 10477 RVA: 0x0055DF8C File Offset: 0x0055C18C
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

		// Token: 0x060028EE RID: 10478 RVA: 0x0055E1AC File Offset: 0x0055C3AC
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

		// Token: 0x060028EF RID: 10479 RVA: 0x0055E1E8 File Offset: 0x0055C3E8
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

		// Token: 0x060028F0 RID: 10480 RVA: 0x0055E250 File Offset: 0x0055C450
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

		// Token: 0x060028F1 RID: 10481 RVA: 0x0055E334 File Offset: 0x0055C534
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

		// Token: 0x060028F2 RID: 10482 RVA: 0x0055E398 File Offset: 0x0055C598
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

		// Token: 0x060028F3 RID: 10483 RVA: 0x0055E3D0 File Offset: 0x0055C5D0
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

		// Token: 0x060028F4 RID: 10484 RVA: 0x0055E418 File Offset: 0x0055C618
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

		// Token: 0x04002076 RID: 8310
		public static uint Latency;

		// Token: 0x04002077 RID: 8311
		private readonly NetworkStream _stream;

		// Token: 0x04002078 RID: 8312
		private Queue<DebugNetworkStream.Packet> _outgoingQueue = new Queue<DebugNetworkStream.Packet>();

		// Token: 0x04002079 RID: 8313
		private Queue<DebugNetworkStream.Packet> _incomingQueue = new Queue<DebugNetworkStream.Packet>();

		// Token: 0x0400207A RID: 8314
		private Exception _writeException;

		// Token: 0x0400207B RID: 8315
		private Exception _readException;

		// Token: 0x0400207C RID: 8316
		private DebugNetworkStream.ReadMode _readMode;

		// Token: 0x0400207D RID: 8317
		private bool _closed;

		// Token: 0x0400207E RID: 8318
		private long _startTicks = Stopwatch.GetTimestamp();

		// Token: 0x0400207F RID: 8319
		private BinaryWriter _logWriter;

		// Token: 0x04002080 RID: 8320
		private ArraySegment<byte> _beginReadBuf;

		// Token: 0x02000389 RID: 905
		private class Packet
		{
			// Token: 0x060028F6 RID: 10486 RVA: 0x0055E4B8 File Offset: 0x0055C6B8
			public bool IsReady()
			{
				return this.BaseTimestamp + TimeSpan.FromMilliseconds(DebugNetworkStream.Latency) <= DateTime.Now;
			}

			// Token: 0x060028F7 RID: 10487 RVA: 0x0055E4DC File Offset: 0x0055C6DC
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

			// Token: 0x04002081 RID: 8321
			public DateTime BaseTimestamp;

			// Token: 0x04002082 RID: 8322
			public ArraySegment<byte> Data;
		}

		// Token: 0x0200038A RID: 906
		private class CompletedAsyncResult : IAsyncResult
		{
			// Token: 0x17000389 RID: 905
			// (get) Token: 0x060028F9 RID: 10489 RVA: 0x0055E516 File Offset: 0x0055C716
			// (set) Token: 0x060028FA RID: 10490 RVA: 0x0055E51E File Offset: 0x0055C71E
			public object AsyncState { get; set; }

			// Token: 0x1700038A RID: 906
			// (get) Token: 0x060028FB RID: 10491 RVA: 0x0055E527 File Offset: 0x0055C727
			// (set) Token: 0x060028FC RID: 10492 RVA: 0x0055E52F File Offset: 0x0055C72F
			public int Read { get; set; }

			// Token: 0x1700038B RID: 907
			// (get) Token: 0x060028FD RID: 10493 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool IsCompleted
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700038C RID: 908
			// (get) Token: 0x060028FE RID: 10494 RVA: 0x0003AE5D File Offset: 0x0003905D
			public bool CompletedSynchronously
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700038D RID: 909
			// (get) Token: 0x060028FF RID: 10495 RVA: 0x0055E538 File Offset: 0x0055C738
			public WaitHandle AsyncWaitHandle
			{
				get
				{
					throw new NotImplementedException();
				}
			}
		}

		// Token: 0x0200038B RID: 907
		private enum ReadMode
		{
			// Token: 0x04002086 RID: 8326
			None,
			// Token: 0x04002087 RID: 8327
			Direct,
			// Token: 0x04002088 RID: 8328
			Buffered
		}
	}
}
