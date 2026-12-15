using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000AE4 RID: 2788
	public class MethodSequenceListItem
	{
		// Token: 0x0600505B RID: 20571 RVA: 0x006D9146 File Offset: 0x006D7346
		public MethodSequenceListItem(string name, Func<bool> method, MethodSequenceListItem parent = null)
		{
			this.Name = name;
			this.Method = method;
			this.Parent = parent;
		}

		// Token: 0x0600505C RID: 20572 RVA: 0x006D9163 File Offset: 0x006D7363
		public bool ShouldAct(List<MethodSequenceListItem> sequence)
		{
			return !this.Skip && sequence.Contains(this) && (this.Parent == null || this.Parent.ShouldAct(sequence));
		}

		// Token: 0x0600505D RID: 20573 RVA: 0x006D9190 File Offset: 0x006D7390
		public bool Act()
		{
			return this.Method();
		}

		// Token: 0x0600505E RID: 20574 RVA: 0x006D91A0 File Offset: 0x006D73A0
		public static void ExecuteSequence(List<MethodSequenceListItem> sequence)
		{
			foreach (MethodSequenceListItem methodSequenceListItem in sequence)
			{
				if (methodSequenceListItem.ShouldAct(sequence) && !methodSequenceListItem.Act())
				{
					break;
				}
			}
		}

		// Token: 0x0600505F RID: 20575 RVA: 0x006D9200 File Offset: 0x006D7400
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"name: ",
				this.Name,
				" skip: ",
				this.Skip.ToString(),
				" parent: ",
				this.Parent
			});
		}

		// Token: 0x040077A3 RID: 30627
		public string Name;

		// Token: 0x040077A4 RID: 30628
		public MethodSequenceListItem Parent;

		// Token: 0x040077A5 RID: 30629
		public Func<bool> Method;

		// Token: 0x040077A6 RID: 30630
		public bool Skip;
	}
}
