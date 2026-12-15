using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000163 RID: 355
	internal class FakeEmptyElementReader : XmlReader
	{
		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x000284B8 File Offset: 0x000278B8
		public override int AttributeCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x000284C8 File Offset: 0x000278C8
		public override string BaseURI
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x000284D8 File Offset: 0x000278D8
		public override void Close()
		{
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x000284E8 File Offset: 0x000278E8
		public override int Depth
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x000284F8 File Offset: 0x000278F8
		public override bool EOF
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00028508 File Offset: 0x00027908
		public override string GetAttribute(int i)
		{
			return null;
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00028518 File Offset: 0x00027918
		public override string GetAttribute(string name, string namespaceURI)
		{
			return null;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00028528 File Offset: 0x00027928
		public override string GetAttribute(string name)
		{
			return null;
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x00028538 File Offset: 0x00027938
		public override bool HasValue
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x00028548 File Offset: 0x00027948
		public override bool IsEmptyElement
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x00028558 File Offset: 0x00027958
		public override string LocalName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00028568 File Offset: 0x00027968
		public override string LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00028578 File Offset: 0x00027978
		public override bool MoveToAttribute(string name, string ns)
		{
			return false;
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00028588 File Offset: 0x00027988
		public override bool MoveToAttribute(string name)
		{
			return false;
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00028598 File Offset: 0x00027998
		public override bool MoveToElement()
		{
			return false;
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x000285A8 File Offset: 0x000279A8
		public override bool MoveToFirstAttribute()
		{
			return false;
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x000285B8 File Offset: 0x000279B8
		public override bool MoveToNextAttribute()
		{
			return false;
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x000285C8 File Offset: 0x000279C8
		public override XmlNameTable NameTable
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x000285D8 File Offset: 0x000279D8
		public override string NamespaceURI
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x000285E8 File Offset: 0x000279E8
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Text;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x000285F8 File Offset: 0x000279F8
		public override string Prefix
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00028608 File Offset: 0x00027A08
		public override bool Read()
		{
			return false;
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00028618 File Offset: 0x00027A18
		public override bool ReadAttributeValue()
		{
			return false;
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x00028628 File Offset: 0x00027A28
		public override ReadState ReadState
		{
			get
			{
				return ReadState.EndOfFile;
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00028638 File Offset: 0x00027A38
		public override void ResolveEntity()
		{
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x00028648 File Offset: 0x00027A48
		public override string Value
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x04000399 RID: 921
		public static readonly FakeEmptyElementReader Instance = new FakeEmptyElementReader();
	}
}
