using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A8E RID: 2702
	public class IssueReport
	{
		// Token: 0x06004F70 RID: 20336 RVA: 0x006D62C3 File Offset: 0x006D44C3
		public IssueReport(string reportText)
		{
			this.timeReported = DateTime.Now;
			this.reportText = reportText;
		}

		// Token: 0x040076B9 RID: 30393
		public DateTime timeReported;

		// Token: 0x040076BA RID: 30394
		public string reportText;
	}
}
