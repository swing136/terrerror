using System;
using System.Linq;

namespace Terraria.GameInput
{
	// Token: 0x020004C8 RID: 1224
	public class TriggersPack
	{
		// Token: 0x06002DB2 RID: 11698 RVA: 0x005AC8CC File Offset: 0x005AAACC
		public void Initialize()
		{
			this.Current.SetupKeys();
			this.Old.SetupKeys();
			this.JustPressed.SetupKeys();
			this.JustReleased.SetupKeys();
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x005AC8FA File Offset: 0x005AAAFA
		public void Reset()
		{
			this.Old.CloneFrom(this.Current);
			this.Current.Reset();
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x005AC918 File Offset: 0x005AAB18
		public void Update()
		{
			this.CompareDiffs(this.JustPressed, this.Old, this.Current);
			this.CompareDiffs(this.JustReleased, this.Current, this.Old);
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x005AC94C File Offset: 0x005AAB4C
		public void CompareDiffs(TriggersSet Bearer, TriggersSet oldset, TriggersSet newset)
		{
			Bearer.Reset();
			foreach (string key in Bearer.KeyStatus.Keys.ToList<string>())
			{
				Bearer.KeyStatus[key] = (newset.KeyStatus[key] && !oldset.KeyStatus[key]);
			}
		}

		// Token: 0x04005EE4 RID: 24292
		public TriggersSet Current = new TriggersSet();

		// Token: 0x04005EE5 RID: 24293
		public TriggersSet Old = new TriggersSet();

		// Token: 0x04005EE6 RID: 24294
		public TriggersSet JustPressed = new TriggersSet();

		// Token: 0x04005EE7 RID: 24295
		public TriggersSet JustReleased = new TriggersSet();
	}
}
