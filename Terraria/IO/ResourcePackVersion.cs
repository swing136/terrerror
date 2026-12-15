using System;
using System.Diagnostics;
using Newtonsoft.Json;

namespace Terraria.IO
{
	// Token: 0x02000115 RID: 277
	[DebuggerDisplay("Version {Major}.{Minor}")]
	public struct ResourcePackVersion : IComparable, IComparable<ResourcePackVersion>
	{
		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06001900 RID: 6400 RVA: 0x004FF294 File Offset: 0x004FD494
		// (set) Token: 0x06001901 RID: 6401 RVA: 0x004FF29C File Offset: 0x004FD49C
		[JsonProperty("major")]
		public int Major { get; private set; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x004FF2A5 File Offset: 0x004FD4A5
		// (set) Token: 0x06001903 RID: 6403 RVA: 0x004FF2AD File Offset: 0x004FD4AD
		[JsonProperty("minor")]
		public int Minor { get; private set; }

		// Token: 0x06001904 RID: 6404 RVA: 0x004FF2B8 File Offset: 0x004FD4B8
		public static ResourcePackVersion Create(int major, int minor)
		{
			return new ResourcePackVersion
			{
				Major = major,
				Minor = minor
			};
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x004FF2DE File Offset: 0x004FD4DE
		public int CompareTo(object obj)
		{
			if (obj == null)
			{
				return 1;
			}
			if (!(obj is ResourcePackVersion))
			{
				throw new ArgumentException("A RatingInformation object is required for comparison.", "obj");
			}
			return this.CompareTo((ResourcePackVersion)obj);
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x004FF30C File Offset: 0x004FD50C
		public int CompareTo(ResourcePackVersion other)
		{
			int num = this.Major.CompareTo(other.Major);
			if (num != 0)
			{
				return num;
			}
			return this.Minor.CompareTo(other.Minor);
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x004FF349 File Offset: 0x004FD549
		public static bool operator ==(ResourcePackVersion lhs, ResourcePackVersion rhs)
		{
			return lhs.CompareTo(rhs) == 0;
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x004FF356 File Offset: 0x004FD556
		public static bool operator !=(ResourcePackVersion lhs, ResourcePackVersion rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x004FF362 File Offset: 0x004FD562
		public static bool operator <(ResourcePackVersion lhs, ResourcePackVersion rhs)
		{
			return lhs.CompareTo(rhs) < 0;
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x004FF36F File Offset: 0x004FD56F
		public static bool operator >(ResourcePackVersion lhs, ResourcePackVersion rhs)
		{
			return lhs.CompareTo(rhs) > 0;
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x004FF37C File Offset: 0x004FD57C
		public override bool Equals(object obj)
		{
			return obj is ResourcePackVersion && this.CompareTo((ResourcePackVersion)obj) == 0;
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x004FF398 File Offset: 0x004FD598
		public override int GetHashCode()
		{
			long num = (long)this.Major;
			long num2 = (long)this.Minor;
			return (num << 32 | num2).GetHashCode();
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x004FF3C1 File Offset: 0x004FD5C1
		public string GetFormattedVersion()
		{
			return this.Major + "." + this.Minor;
		}
	}
}
