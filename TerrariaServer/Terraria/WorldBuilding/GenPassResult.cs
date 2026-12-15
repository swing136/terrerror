using System;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000165 RID: 357
	public class GenPassResult
	{
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600191D RID: 6429 RVA: 0x004F3E25 File Offset: 0x004F2025
		// (set) Token: 0x0600191E RID: 6430 RVA: 0x004F3E2D File Offset: 0x004F202D
		public string Name { get; set; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x004F3E36 File Offset: 0x004F2036
		// (set) Token: 0x06001920 RID: 6432 RVA: 0x004F3E3E File Offset: 0x004F203E
		public int DurationMs { get; set; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06001921 RID: 6433 RVA: 0x004F3E47 File Offset: 0x004F2047
		// (set) Token: 0x06001922 RID: 6434 RVA: 0x004F3E4F File Offset: 0x004F204F
		public int RandNext { get; set; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06001923 RID: 6435 RVA: 0x004F3E58 File Offset: 0x004F2058
		// (set) Token: 0x06001924 RID: 6436 RVA: 0x004F3E60 File Offset: 0x004F2060
		public uint? Hash { get; set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06001925 RID: 6437 RVA: 0x004F3E69 File Offset: 0x004F2069
		// (set) Token: 0x06001926 RID: 6438 RVA: 0x004F3E71 File Offset: 0x004F2071
		public bool Skipped { get; set; }

		// Token: 0x06001927 RID: 6439 RVA: 0x004F3E7C File Offset: 0x004F207C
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

		// Token: 0x06001928 RID: 6440 RVA: 0x004F3EE8 File Offset: 0x004F20E8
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
