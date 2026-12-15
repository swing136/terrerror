using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000A7F RID: 2687
	public class IssueReport
	{
		// Token: 0x06004F0C RID: 20236 RVA: 0x006D325E File Offset: 0x006D145E
		public IssueReport(string reportText)
		{
			this.timeReported = DateTime.Now;
			this.reportText = reportText;
		}

		// Token: 0x04007682 RID: 30338
		public DateTime timeReported;

		// Token: 0x04007683 RID: 30339
		public string reportText;
	}
}
