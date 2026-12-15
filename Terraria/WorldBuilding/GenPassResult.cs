using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000160 RID: 352
	public class GenPassResult
	{
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06001C53 RID: 7251 RVA: 0x00525EAB File Offset: 0x005240AB
		// (set) Token: 0x06001C54 RID: 7252 RVA: 0x00525EB3 File Offset: 0x005240B3
		public string Name { get; set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06001C55 RID: 7253 RVA: 0x00525EBC File Offset: 0x005240BC
		// (set) Token: 0x06001C56 RID: 7254 RVA: 0x00525EC4 File Offset: 0x005240C4
		public int DurationMs { get; set; }

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06001C57 RID: 7255 RVA: 0x00525ECD File Offset: 0x005240CD
		// (set) Token: 0x06001C58 RID: 7256 RVA: 0x00525ED5 File Offset: 0x005240D5
		public int RandNext { get; set; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06001C59 RID: 7257 RVA: 0x00525EDE File Offset: 0x005240DE
		// (set) Token: 0x06001C5A RID: 7258 RVA: 0x00525EE6 File Offset: 0x005240E6
		public uint? Hash { get; set; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06001C5B RID: 7259 RVA: 0x00525EEF File Offset: 0x005240EF
		// (set) Token: 0x06001C5C RID: 7260 RVA: 0x00525EF7 File Offset: 0x005240F7
		public bool Skipped { get; set; }

		// Token: 0x06001C5D RID: 7261 RVA: 0x00525F00 File Offset: 0x00524100
		public override string ToString()
		{
			if (this.Skipped)
			{
				return string.Format("Pass - {0}: Skipped", this.Name);
			}
			return string.Format("Pass - {0}: {1}ms, rand: {2:X8}, hash: {3:X8}", new object[]
			{
				this.Name,
				this.DurationMs,
				this.RandNext,
				this.Hash
			});
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x00525F6C File Offset: 0x0052416C
		public bool Matches(GenPassResult other)
		{
			if (!(this.Name == other.Name) || this.RandNext != other.RandNext || this.Skipped != other.Skipped)
			{
				return false;
			}
			if (this.Hash != null && other.Hash != null)
			{
				uint? hash = this.Hash;
				uint? hash2 = other.Hash;
				return hash.GetValueOrDefault() == hash2.GetValueOrDefault() & hash != null == (hash2 != null);
			}
			return true;
		}
	}
}
