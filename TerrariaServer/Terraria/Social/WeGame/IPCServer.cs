using System;
using System.IO;
using System.IO.Pipes;
using System.Threading;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002D2 RID: 722
	public class IPCServer : IPCBase
	{
		// Token: 0x1400002D RID: 45
		// (add) Token: 0x060022F2 RID: 8946 RVA: 0x005300BC File Offset: 0x0052E2BC
		// (remove) Token: 0x060022F3 RID: 8947 RVA: 0x005300F4 File Offset: 0x0052E2F4
		public event Action OnClientAccess;

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x060022F4 RID: 8948 RVA: 0x0052FC22 File Offset: 0x0052DE22
		// (remove) Token: 0x060022F5 RID: 8949 RVA: 0x0052FC3B File Offset: 0x0052DE3B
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

		// Token: 0x060022F6 RID: 8950 RVA: 0x00530129 File Offset: 0x0052E329
		private NamedPipeServerStream GetPipeStream()
		{
			return (NamedPipeServerStream)this._pipeStream;
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x00530136 File Offset: 0x0052E336
		public void Init(string serverName)
		{
			this._serverName = serverName;
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x0053013F File Offset: 0x0052E33F
		private void LazyCreatePipe()
		{
			if (this.GetPipeStream() == null)
			{
				this._pipeStream = new NamedPipeServerStream(this._serverName, PipeDirection.InOut, 1, PipeTransmissionMode.Message, PipeOptions.Asynchronous);
				this._cancelTokenSrc = new CancellationTokenSource();
			}
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x00530170 File Offset: 0x0052E370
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

		// Token: 0x060022FA RID: 8954 RVA: 0x005301B5 File Offset: 0x0052E3B5
		public void StartListen()
		{
			this.LazyCreatePipe();
			WeGameHelper.WriteDebugString("begin listen", new object[0]);
			this.GetPipeStream().BeginWaitForConnection(new AsyncCallback(this.ConnectionCallback), this._cancelTokenSrc.Token);
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x005301F5 File Offset: 0x0052E3F5
		private void RestartListen()
		{
			this.StartListen();
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x00530200 File Offset: 0x0052E400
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

		// Token: 0x060022FD RID: 8957 RVA: 0x00530298 File Offset: 0x0052E498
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

		// Token: 0x060022FE RID: 8958 RVA: 0x0053030C File Offset: 0x0052E50C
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

		// Token: 0x060022FF RID: 8959 RVA: 0x00530330 File Offset: 0x0052E530
		private void CheckFlagAndFireEvent()
		{
			this.ProcessClientAccessEvent();
			this.ProcessDataArriveEvent();
			this.ProcessPipeBrokenEvent();
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x00530344 File Offset: 0x0052E544
		private void ProcessPipeBrokenEvent()
		{
			if (this._pipeBrokenFlag)
			{
				this.Reset();
				this._pipeBrokenFlag = false;
				this.RestartListen();
			}
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x00530365 File Offset: 0x0052E565
		public void Tick()
		{
			this.CheckFlagAndFireEvent();
		}

		// Token: 0x04001CE1 RID: 7393
		private string _serverName;

		// Token: 0x04001CE2 RID: 7394
		private bool _haveClientAccessFlag;
	}
}
