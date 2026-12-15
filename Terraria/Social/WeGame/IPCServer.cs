using System;
using System.IO;
using System.IO.Pipes;
using System.Threading;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000325 RID: 805
	public class IPCServer : IPCBase
	{
		// Token: 0x14000036 RID: 54
		// (add) Token: 0x060026A6 RID: 9894 RVA: 0x00557780 File Offset: 0x00555980
		// (remove) Token: 0x060026A7 RID: 9895 RVA: 0x005577B8 File Offset: 0x005559B8
		public event Action OnClientAccess;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x060026A8 RID: 9896 RVA: 0x005572E6 File Offset: 0x005554E6
		// (remove) Token: 0x060026A9 RID: 9897 RVA: 0x005572FF File Offset: 0x005554FF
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

		// Token: 0x060026AA RID: 9898 RVA: 0x005577ED File Offset: 0x005559ED
		private NamedPipeServerStream GetPipeStream()
		{
			return (NamedPipeServerStream)this._pipeStream;
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x005577FA File Offset: 0x005559FA
		public void Init(string serverName)
		{
			this._serverName = serverName;
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x00557803 File Offset: 0x00555A03
		private void LazyCreatePipe()
		{
			if (this.GetPipeStream() == null)
			{
				this._pipeStream = new NamedPipeServerStream(this._serverName, PipeDirection.InOut, 1, PipeTransmissionMode.Message, PipeOptions.Asynchronous);
				this._cancelTokenSrc = new CancellationTokenSource();
			}
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x00557834 File Offset: 0x00555A34
		public override void ReadCallback(IAsyncResult result)
		{
			IPCContent ipccontent = (IPCContent)result.AsyncState;
			base.ReadCallback(result);
			if (!ipccontent.CancelToken.IsCancellationRequested)
			{
				this.ContinueReadOrWait();
				return;
			}
			WeGameHelper.WriteDebugString("servcer.ReadCallback cancel", new object[0]);
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x00557879 File Offset: 0x00555A79
		public void StartListen()
		{
			this.LazyCreatePipe();
			WeGameHelper.WriteDebugString("begin listen", new object[0]);
			this.GetPipeStream().BeginWaitForConnection(new AsyncCallback(this.ConnectionCallback), this._cancelTokenSrc.Token);
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x005578B9 File Offset: 0x00555AB9
		private void RestartListen()
		{
			this.StartListen();
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x005578C4 File Offset: 0x00555AC4
		private void ConnectionCallback(IAsyncResult result)
		{
			try
			{
				this._haveClientAccessFlag = true;
				WeGameHelper.WriteDebugString("Connected in", new object[0]);
				this.GetPipeStream().EndWaitForConnection(result);
				if (!((CancellationToken)result.AsyncState).IsCancellationRequested)
				{
					this.BeginReadData();
				}
				else
				{
					WeGameHelper.WriteDebugString("ConnectionCallback but user cancel", new object[0]);
				}
			}
			catch (IOException ex)
			{
				this._pipeBrokenFlag = true;
				WeGameHelper.WriteDebugString("ConnectionCallback Exception, {0}", new object[]
				{
					ex.Message
				});
			}
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x0055795C File Offset: 0x00555B5C
		public void ContinueReadOrWait()
		{
			if (this.GetPipeStream().IsConnected)
			{
				this.BeginReadData();
				return;
			}
			try
			{
				this.GetPipeStream().BeginWaitForConnection(new AsyncCallback(this.ConnectionCallback), null);
			}
			catch (IOException ex)
			{
				this._pipeBrokenFlag = true;
				WeGameHelper.WriteDebugString("ContinueReadOrWait Exception, {0}", new object[]
				{
					ex.Message
				});
			}
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x005579D0 File Offset: 0x00555BD0
		private void ProcessClientAccessEvent()
		{
			if (this._haveClientAccessFlag)
			{
				if (this.OnClientAccess != null)
				{
					this.OnClientAccess();
				}
				this._haveClientAccessFlag = false;
			}
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x005579F4 File Offset: 0x00555BF4
		private void CheckFlagAndFireEvent()
		{
			this.ProcessClientAccessEvent();
			this.ProcessDataArriveEvent();
			this.ProcessPipeBrokenEvent();
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x00557A08 File Offset: 0x00555C08
		private void ProcessPipeBrokenEvent()
		{
			if (this._pipeBrokenFlag)
			{
				this.Reset();
				this._pipeBrokenFlag = false;
				this.RestartListen();
			}
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x00557A29 File Offset: 0x00555C29
		public void Tick()
		{
			this.CheckFlagAndFireEvent();
		}

		// Token: 0x04001F54 RID: 8020
		private string _serverName;

		// Token: 0x04001F55 RID: 8021
		private bool _haveClientAccessFlag;
	}
}
