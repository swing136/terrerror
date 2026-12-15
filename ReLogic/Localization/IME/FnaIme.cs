using System;

namespace ReLogic.Localization.IME
{
	// Token: 0x0200000F RID: 15
	internal class FnaIme : PlatformIme
	{
		// Token: 0x06000054 RID: 84 RVA: 0x00002A1F File Offset: 0x00000C1F
		private void OnCharCallback(char key)
		{
			if (base.IsEnabled && this.OnKeyPress != null)
			{
				this.OnKeyPress(key);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002A3D File Offset: 0x00000C3D
		public override uint CandidateCount
		{
			get
			{
				return 0U;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002A40 File Offset: 0x00000C40
		public override string CompositionString
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002A47 File Offset: 0x00000C47
		public override bool IsCandidateListVisible
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002A4A File Offset: 0x00000C4A
		public override uint SelectedCandidate
		{
			get
			{
				return 0U;
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002A4D File Offset: 0x00000C4D
		public override string GetCandidate(uint index)
		{
			return string.Empty;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002A54 File Offset: 0x00000C54
		protected override void Dispose(bool disposing)
		{
			if (!this._disposedValue)
			{
				if (base.IsEnabled)
				{
					base.Disable();
				}
				this._disposedValue = true;
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002A78 File Offset: 0x00000C78
		~FnaIme()
		{
			this.Dispose(false);
		}

		// Token: 0x04000026 RID: 38
		private bool _disposedValue;
	}
}
