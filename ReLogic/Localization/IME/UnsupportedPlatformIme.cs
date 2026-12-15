using System;

namespace ReLogic.Localization.IME
{
	// Token: 0x02000025 RID: 37
	public class UnsupportedPlatformIme : PlatformIme
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x000043B7 File Offset: 0x000025B7
		public override uint CandidateCount
		{
			get
			{
				return 0U;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x000043BA File Offset: 0x000025BA
		public override string CompositionString
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000043C1 File Offset: 0x000025C1
		public override bool IsCandidateListVisible
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000043C4 File Offset: 0x000025C4
		public override uint SelectedCandidate
		{
			get
			{
				return 0U;
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000043C7 File Offset: 0x000025C7
		public override string GetCandidate(uint index)
		{
			return string.Empty;
		}
	}
}
