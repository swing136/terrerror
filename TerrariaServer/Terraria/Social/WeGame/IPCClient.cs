using System;
using System.IO.Pipes;
using System.Threading;
using System.Threading.Tasks;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002D3 RID: 723
	public class IPCClient : IPCBase
	{
		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06002303 RID: 8963 RVA: 0x00530378 File Offset: 0x0052E578
		// (remove) Token: 0x06002304 RID: 8964 RVA: 0x005303B0 File Offset: 0x0052E5B0
		public event Action OnConnected;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06002305 RID: 8965 RVA: 0x0052FC22 File Offset: 0x0052DE22
		// (remove) Token: 0x06002306 RID: 8966 RVA: 0x0052FC3B File Offset: 0x0052DE3B
		public override event Action<byte[]> OnDataArrive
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

		// Token: 0x06002307 RID: 8967 RVA: 0x005303E5 File Offset: 0x0052E5E5
		private NamedPipeClientStream GetPipeStream()
		{
			return (NamedPipeClientStream)this._pipeStream;
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x005303F2 File Offset: 0x0052E5F2
		private void ProcessConnectedEvent()
		{
			if (this._connectedFlag)
			{
				if (this.OnConnected != null)
				{
					this.OnConnected();
				}
				this._connectedFlag = false;
			}
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x00530416 File Offset: 0x0052E616
		private void ProcessPipeBrokenEvent()
		{
			if (this._pipeBrokenFlag)
			{
				this.Reset();
				this._pipeBrokenFlag = false;
			}
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x00530431 File Offset: 0x0052E631
		private void CheckFlagAndFireEvent()
		{
			this.ProcessConnectedEvent();
			this.ProcessDataArriveEvent();
			this.ProcessPipeBrokenEvent();
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x0001997E File Offset: 0x00017B7E
		public void Init(string clientName)
		{
		}

		// Token: 0x0600230C RID: 8972 RVA: 0x00530448 File Offset: 0x0052E648
		public void ConnectTo(string serverName)
		{
			if (this.GetPipeStream() == null)
			{
				this._pipeStream = new NamedPipeClientStream(".", serverName, PipeDirection.InOut, PipeOptions.Asynchronous);
				this._cancelTokenSrc = new CancellationTokenSource();
				Task.Factory.StartNew(delegate(object content)
				{
					this.GetPipeStream().Connect();
					if (!((CancellationToken)content).IsCancellationRequested)
					{
						this.GetPipeStream().ReadMode = PipeTransmissionMode.Message;
						this.BeginReadData();
						this._connectedFlag = true;
					}
				}, this._cancelTokenSrc.Token);
			}
		}

		// Token: 0x0600230D RID: 8973 RVA: 0x005304A6 File Offset: 0x0052E6A6
		public void Tick()
		{
			this.CheckFlagAndFireEvent();
		}

		// Token: 0x0600230E RID: 8974 RVA: 0x005304B0 File Offset: 0x0052E6B0
		public override void ReadCallback(IAsyncResult result)
		{
			IPCContent ipccontent = (IPCContent)result.AsyncState;
			base.ReadCallback(result);
			if (!ipccontent.CancelToken.IsCancellationRequested)
			{
				if (this.GetPipeStream().IsConnected)
				{
					this.BeginReadData();
					return;
				}
			}
			else
			{
				WeGameHelper.WriteDebugString("ReadCallback cancel", new object[0]);
			}
		}

		// Token: 0x04001CE4 RID: 7396
		private bool _connectedFlag;
	}
}
