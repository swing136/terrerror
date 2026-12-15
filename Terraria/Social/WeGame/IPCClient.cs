using System;
using System.IO.Pipes;
using System.Threading;
using System.Threading.Tasks;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000326 RID: 806
	public class IPCClient : IPCBase
	{
		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060026B7 RID: 9911 RVA: 0x00557A3C File Offset: 0x00555C3C
		// (remove) Token: 0x060026B8 RID: 9912 RVA: 0x00557A74 File Offset: 0x00555C74
		public event Action OnConnected;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x060026B9 RID: 9913 RVA: 0x005572E6 File Offset: 0x005554E6
		// (remove) Token: 0x060026BA RID: 9914 RVA: 0x005572FF File Offset: 0x005554FF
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

		// Token: 0x060026BB RID: 9915 RVA: 0x00557AA9 File Offset: 0x00555CA9
		private NamedPipeClientStream GetPipeStream()
		{
			return (NamedPipeClientStream)this._pipeStream;
		}

		// Token: 0x060026BC RID: 9916 RVA: 0x00557AB6 File Offset: 0x00555CB6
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

		// Token: 0x060026BD RID: 9917 RVA: 0x00557ADA File Offset: 0x00555CDA
		private void ProcessPipeBrokenEvent()
		{
			if (this._pipeBrokenFlag)
			{
				this.Reset();
				this._pipeBrokenFlag = false;
			}
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x00557AF5 File Offset: 0x00555CF5
		private void CheckFlagAndFireEvent()
		{
			this.ProcessConnectedEvent();
			this.ProcessDataArriveEvent();
			this.ProcessPipeBrokenEvent();
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void Init(string clientName)
		{
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x00557B0C File Offset: 0x00555D0C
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

		// Token: 0x060026C1 RID: 9921 RVA: 0x00557B6A File Offset: 0x00555D6A
		public void Tick()
		{
			this.CheckFlagAndFireEvent();
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x00557B74 File Offset: 0x00555D74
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

		// Token: 0x04001F57 RID: 8023
		private bool _connectedFlag;
	}
}
