using System;
using System.Linq;

namespace Terraria.GameInput
{
	// Token: 0x02000155 RID: 341
	public class TriggersPack
	{
		// Token: 0x06001B2F RID: 6959 RVA: 0x0051D95C File Offset: 0x0051BB5C
		public void Initialize()
		{
			this.Current.SetupKeys();
			this.Old.SetupKeys();
			this.JustPressed.SetupKeys();
			this.JustReleased.SetupKeys();
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x0051D98A File Offset: 0x0051BB8A
		public void Reset()
		{
			this.Old.CloneFrom(this.Current);
			this.Current.Reset();
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x0051D9A8 File Offset: 0x0051BBA8
		public void Update()
		{
			this.CompareDiffs(this.JustPressed, this.Old, this.Current);
			this.CompareDiffs(this.JustReleased, this.Current, this.Old);
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x0051D9DC File Offset: 0x0051BBDC
		public void CompareDiffs(TriggersSet Bearer, TriggersSet oldset, TriggersSet newset)
		{
			Bearer.Reset();
			foreach (string key in Bearer.KeyStatus.Keys.ToList<string>())
			{
				Bearer.KeyStatus[key] = (newset.KeyStatus[key] && !oldset.KeyStatus[key]);
			}
		}

		// Token: 0x040016DF RID: 5855
		public TriggersSet Current = new TriggersSet();

		// Token: 0x040016E0 RID: 5856
		public TriggersSet Old = new TriggersSet();

		// Token: 0x040016E1 RID: 5857
		public TriggersSet JustPressed = new TriggersSet();

		// Token: 0x040016E2 RID: 5858
		public TriggersSet JustReleased = new TriggersSet();
	}
}
