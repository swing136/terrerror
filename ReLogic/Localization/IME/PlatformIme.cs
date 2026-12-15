using System;

namespace ReLogic.Localization.IME
{
	// Token: 0x0200000E RID: 14
	public abstract class PlatformIme : IDisposable
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000044 RID: 68
		public abstract string CompositionString { get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000045 RID: 69
		public abstract bool IsCandidateListVisible { get; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000046 RID: 70
		public abstract uint SelectedCandidate { get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000047 RID: 71
		public abstract uint CandidateCount { get; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002973 File Offset: 0x00000B73
		// (set) Token: 0x06000049 RID: 73 RVA: 0x0000297B File Offset: 0x00000B7B
		public bool IsEnabled { get; private set; }

		// Token: 0x0600004A RID: 74 RVA: 0x00002984 File Offset: 0x00000B84
		public PlatformIme()
		{
			this.IsEnabled = false;
		}

		// Token: 0x0600004B RID: 75
		public abstract string GetCandidate(uint index);

		// Token: 0x0600004C RID: 76 RVA: 0x00002993 File Offset: 0x00000B93
		public void Enable()
		{
			if (!this.IsEnabled)
			{
				this.OnEnable();
				this.IsEnabled = true;
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000029AA File Offset: 0x00000BAA
		public void Disable()
		{
			if (this.IsEnabled)
			{
				this.OnDisable();
				this.IsEnabled = false;
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000029C1 File Offset: 0x00000BC1
		protected virtual void OnEnable()
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000029C3 File Offset: 0x00000BC3
		protected virtual void OnDisable()
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000029C5 File Offset: 0x00000BC5
		protected virtual void Dispose(bool disposing)
		{
			if (!this._disposedValue)
			{
				this._disposedValue = true;
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000029D8 File Offset: 0x00000BD8
		~PlatformIme()
		{
			this.Dispose(false);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002A08 File Offset: 0x00000C08
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000023 RID: 35
		public Action<char> OnKeyPress;

		// Token: 0x04000024 RID: 36
		private bool _disposedValue;
	}
}
