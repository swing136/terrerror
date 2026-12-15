using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000324 RID: 804
	public abstract class IPCBase
	{
		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06002698 RID: 9880 RVA: 0x005572DE File Offset: 0x005554DE
		// (set) Token: 0x06002697 RID: 9879 RVA: 0x005572D5 File Offset: 0x005554D5
		public int BufferSize { get; set; }

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06002699 RID: 9881 RVA: 0x005572E6 File Offset: 0x005554E6
		// (remove) Token: 0x0600269A RID: 9882 RVA: 0x005572FF File Offset: 0x005554FF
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

		// Token: 0x0600269B RID: 9883 RVA: 0x00557318 File Offset: 0x00555518
		public IPCBase()
		{
			this.BufferSize = 256;
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x00557358 File Offset: 0x00555558
		protected void AddPackToList(List<byte> pack)
		{
			object listLock = this._listLock;
			lock (listLock)
			{
				this._producer.Add(pack);
				this._haveDataToReadFlag = true;
			}
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x005573A8 File Offset: 0x005555A8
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

		// Token: 0x0600269E RID: 9886 RVA: 0x0055741C File Offset: 0x0055561C
		protected bool HaveDataToRead()
		{
			return this._haveDataToReadFlag;
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x00557426 File Offset: 0x00555626
		public virtual void Reset()
		{
			this._cancelTokenSrc.Cancel();
			this._pipeStream.Dispose();
			this._pipeStream = null;
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x00557448 File Offset: 0x00555648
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

		// Token: 0x060026A1 RID: 9889 RVA: 0x005574BC File Offset: 0x005556BC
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

		// Token: 0x060026A2 RID: 9890 RVA: 0x0055756C File Offset: 0x0055576C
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

		// Token: 0x060026A3 RID: 9891 RVA: 0x00557688 File Offset: 0x00555888
		public virtual bool Send(string value)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(value);
			return this.Send(bytes);
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x005576A8 File Offset: 0x005558A8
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

		// Token: 0x060026A5 RID: 9893 RVA: 0x00557728 File Offset: 0x00555928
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

		// Token: 0x04001F4A RID: 8010
		private List<List<byte>> _producer = new List<List<byte>>();

		// Token: 0x04001F4B RID: 8011
		private List<List<byte>> _consumer = new List<List<byte>>();

		// Token: 0x04001F4C RID: 8012
		private List<byte> _totalData = new List<byte>();

		// Token: 0x04001F4D RID: 8013
		private object _listLock = new object();

		// Token: 0x04001F4E RID: 8014
		private volatile bool _haveDataToReadFlag;

		// Token: 0x04001F4F RID: 8015
		protected volatile bool _pipeBrokenFlag;

		// Token: 0x04001F50 RID: 8016
		protected PipeStream _pipeStream;

		// Token: 0x04001F51 RID: 8017
		protected CancellationTokenSource _cancelTokenSrc;

		// Token: 0x04001F52 RID: 8018
		protected Action<byte[]> _onDataArrive;
	}
}
