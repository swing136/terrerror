using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002D1 RID: 721
	public abstract class IPCBase
	{
		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060022E4 RID: 8932 RVA: 0x0052FC1A File Offset: 0x0052DE1A
		// (set) Token: 0x060022E3 RID: 8931 RVA: 0x0052FC11 File Offset: 0x0052DE11
		public int BufferSize { get; set; }

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060022E5 RID: 8933 RVA: 0x0052FC22 File Offset: 0x0052DE22
		// (remove) Token: 0x060022E6 RID: 8934 RVA: 0x0052FC3B File Offset: 0x0052DE3B
		public virtual event Action<byte[]> OnDataArrive
		{
			add
			{
				this._onDataArrive = (Action<byte[]>)Delegate.Combine(this._onDataArrive, value);
			}
			remove
			{
				this._onDataArrive = (Action<byte[]>)Delegate.Remove(this._onDataArrive, value);
			}
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x0052FC54 File Offset: 0x0052DE54
		public IPCBase()
		{
			this.BufferSize = 256;
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x0052FC94 File Offset: 0x0052DE94
		protected void AddPackToList(List<byte> pack)
		{
			object listLock = this._listLock;
			lock (listLock)
			{
				this._producer.Add(pack);
				this._haveDataToReadFlag = true;
			}
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x0052FCE4 File Offset: 0x0052DEE4
		protected List<List<byte>> GetPackList()
		{
			List<List<byte>> result = null;
			object listLock = this._listLock;
			lock (listLock)
			{
				List<List<byte>> producer = this._producer;
				this._producer = this._consumer;
				this._consumer = producer;
				this._producer.Clear();
				result = this._consumer;
				this._haveDataToReadFlag = false;
			}
			return result;
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x0052FD58 File Offset: 0x0052DF58
		protected bool HaveDataToRead()
		{
			return this._haveDataToReadFlag;
		}

		// Token: 0x060022EB RID: 8939 RVA: 0x0052FD62 File Offset: 0x0052DF62
		public virtual void Reset()
		{
			this._cancelTokenSrc.Cancel();
			this._pipeStream.Dispose();
			this._pipeStream = null;
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x0052FD84 File Offset: 0x0052DF84
		public virtual void ProcessDataArriveEvent()
		{
			if (this.HaveDataToRead())
			{
				List<List<byte>> packList = this.GetPackList();
				if (packList != null && this._onDataArrive != null)
				{
					foreach (List<byte> list in packList)
					{
						this._onDataArrive(list.ToArray());
					}
				}
			}
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x0052FDF8 File Offset: 0x0052DFF8
		protected virtual bool BeginReadData()
		{
			bool result = false;
			IPCContent ipccontent = new IPCContent
			{
				data = new byte[this.BufferSize],
				CancelToken = this._cancelTokenSrc.Token
			};
			WeGameHelper.WriteDebugString("BeginReadData", new object[0]);
			try
			{
				if (this._pipeStream != null)
				{
					this._pipeStream.BeginRead(ipccontent.data, 0, this.BufferSize, new AsyncCallback(this.ReadCallback), ipccontent);
					result = true;
				}
			}
			catch (IOException ex)
			{
				this._pipeBrokenFlag = true;
				WeGameHelper.WriteDebugString("BeginReadData Exception, {0}", new object[]
				{
					ex.Message
				});
			}
			return result;
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x0052FEA8 File Offset: 0x0052E0A8
		public virtual void ReadCallback(IAsyncResult result)
		{
			WeGameHelper.WriteDebugString("ReadCallback: " + Thread.CurrentThread.ManagedThreadId.ToString(), new object[0]);
			IPCContent ipccontent = (IPCContent)result.AsyncState;
			try
			{
				int num = this._pipeStream.EndRead(result);
				if (!ipccontent.CancelToken.IsCancellationRequested)
				{
					if (num > 0)
					{
						this._totalData.AddRange(ipccontent.data.Take(num));
						if (this._pipeStream.IsMessageComplete)
						{
							this.AddPackToList(this._totalData);
							this._totalData = new List<byte>();
						}
					}
				}
				else
				{
					WeGameHelper.WriteDebugString("IPCBase.ReadCallback.cancel", new object[0]);
				}
			}
			catch (IOException ex)
			{
				this._pipeBrokenFlag = true;
				WeGameHelper.WriteDebugString("ReadCallback Exception, {0}", new object[]
				{
					ex.Message
				});
			}
			catch (InvalidOperationException ex2)
			{
				this._pipeBrokenFlag = true;
				WeGameHelper.WriteDebugString("ReadCallback Exception, {0}", new object[]
				{
					ex2.Message
				});
			}
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x0052FFC4 File Offset: 0x0052E1C4
		public virtual bool Send(string value)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(value);
			return this.Send(bytes);
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x0052FFE4 File Offset: 0x0052E1E4
		public virtual bool Send(byte[] data)
		{
			bool result = false;
			if (this._pipeStream != null && this._pipeStream.IsConnected)
			{
				try
				{
					this._pipeStream.BeginWrite(data, 0, data.Length, new AsyncCallback(this.SendCallback), null);
					result = true;
				}
				catch (IOException ex)
				{
					this._pipeBrokenFlag = true;
					WeGameHelper.WriteDebugString("Send Exception, {0}", new object[]
					{
						ex.Message
					});
				}
			}
			return result;
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x00530064 File Offset: 0x0052E264
		protected virtual void SendCallback(IAsyncResult result)
		{
			try
			{
				if (this._pipeStream != null)
				{
					this._pipeStream.EndWrite(result);
				}
			}
			catch (IOException ex)
			{
				this._pipeBrokenFlag = true;
				WeGameHelper.WriteDebugString("SendCallback Exception, {0}", new object[]
				{
					ex.Message
				});
			}
		}

		// Token: 0x04001CD7 RID: 7383
		private List<List<byte>> _producer = new List<List<byte>>();

		// Token: 0x04001CD8 RID: 7384
		private List<List<byte>> _consumer = new List<List<byte>>();

		// Token: 0x04001CD9 RID: 7385
		private List<byte> _totalData = new List<byte>();

		// Token: 0x04001CDA RID: 7386
		private object _listLock = new object();

		// Token: 0x04001CDB RID: 7387
		private volatile bool _haveDataToReadFlag;

		// Token: 0x04001CDC RID: 7388
		protected volatile bool _pipeBrokenFlag;

		// Token: 0x04001CDD RID: 7389
		protected PipeStream _pipeStream;

		// Token: 0x04001CDE RID: 7390
		protected CancellationTokenSource _cancelTokenSrc;

		// Token: 0x04001CDF RID: 7391
		protected Action<byte[]> _onDataArrive;
	}
}
