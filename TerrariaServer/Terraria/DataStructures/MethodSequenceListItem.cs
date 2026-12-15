using System;
using System.Collections.Generic;

namespace Terraria.DataStructures
{
	// Token: 0x02000AE3 RID: 2787
	public class MethodSequenceListItem
	{
		// Token: 0x06005052 RID: 20562 RVA: 0x006D741A File Offset: 0x006D561A
		public MethodSequenceListItem(string name, Func<bool> method, MethodSequenceListItem parent = null)
		{
			this.Name = name;
			this.Method = method;
			this.Parent = parent;
		}

		// Token: 0x06005053 RID: 20563 RVA: 0x006D7437 File Offset: 0x006D5637
		public bool ShouldAct(List<MethodSequenceListItem> sequence)
		{
			return !this.Skip && sequence.Contains(this) && (this.Parent == null || this.Parent.ShouldAct(sequence));
		}

		// Token: 0x06005054 RID: 20564 RVA: 0x006D7464 File Offset: 0x006D5664
		public bool Act()
		{
			return this.Method();
		}

		// Token: 0x06005055 RID: 20565 RVA: 0x006D7474 File Offset: 0x006D5674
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

		// Token: 0x06005056 RID: 20566 RVA: 0x006D74D4 File Offset: 0x006D56D4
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

		// Token: 0x0400779C RID: 30620
		public string Name;

		// Token: 0x0400779D RID: 30621
		public MethodSequenceListItem Parent;

		// Token: 0x0400779E RID: 30622
		public Func<bool> Method;

		// Token: 0x0400779F RID: 30623
		public bool Skip;
	}
}
