using System;
using System.Diagnostics;
using Newtonsoft.Json;

namespace Terraria.IO
{
	// Token: 0x0200033B RID: 827
	[DebuggerDisplay("Version {Major}.{Minor}")]
	public struct ResourcePackVersion : IComparable, IComparable<ResourcePackVersion>
	{
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x00537888 File Offset: 0x00535A88
		// (set) Token: 0x060025BB RID: 9659 RVA: 0x00537890 File Offset: 0x00535A90
		[JsonProperty("major")]
		public int Major { get; private set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060025BC RID: 9660 RVA: 0x00537899 File Offset: 0x00535A99
		// (set) Token: 0x060025BD RID: 9661 RVA: 0x005378A1 File Offset: 0x00535AA1
		[JsonProperty("minor")]
		public int Minor { get; private set; }

		// Token: 0x060025BE RID: 9662 RVA: 0x005378AC File Offset: 0x00535AAC
		public static ResourcePackVersion Create(int major, int minor)
		{
			return new ResourcePackVersion
			{
				Major = major,
				Minor = minor
			};
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x005378D2 File Offset: 0x00535AD2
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

		// Token: 0x060025C0 RID: 9664 RVA: 0x00537900 File Offset: 0x00535B00
		public int CompareTo(ResourcePackVersion other)
		{
			int num = this.Major.CompareTo(other.Major);
			if (num != 0)
			{
				return num;
			}
			return this.Minor.CompareTo(other.Minor);
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x0053793D File Offset: 0x00535B3D
		public static bool operator ==(ResourcePackVersion lhs, ResourcePackVersion rhs)
		{
			return lhs.CompareTo(rhs) == 0;
		}

		// Token: 0x060025C2 RID: 9666 RVA: 0x0053794A File Offset: 0x00535B4A
		public static bool operator !=(ResourcePackVersion lhs, ResourcePackVersion rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x00537956 File Offset: 0x00535B56
		public static bool operator <(ResourcePackVersion lhs, ResourcePackVersion rhs)
		{
			return lhs.CompareTo(rhs) < 0;
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x00537963 File Offset: 0x00535B63
		public static bool operator >(ResourcePackVersion lhs, ResourcePackVersion rhs)
		{
			return lhs.CompareTo(rhs) > 0;
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x00537970 File Offset: 0x00535B70
		public override bool Equals(object obj)
		{
			return obj is ResourcePackVersion && this.CompareTo((ResourcePackVersion)obj) == 0;
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x0053798C File Offset: 0x00535B8C
		public override int GetHashCode()
		{
			long num = (long)this.Major;
			long num2 = (long)this.Minor;
			return (num << 32 | num2).GetHashCode();
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x005379B5 File Offset: 0x00535BB5
		public string GetFormattedVersion()
		{
			return this.Major + "." + this.Minor;
		}
	}
}
