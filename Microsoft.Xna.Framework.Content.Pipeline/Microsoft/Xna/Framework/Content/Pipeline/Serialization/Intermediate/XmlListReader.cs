using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000165 RID: 357
	internal class XmlListReader
	{
		// Token: 0x06000842 RID: 2114 RVA: 0x00028E30 File Offset: 0x00028230
		public XmlListReader(IntermediateReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.reader = reader;
			string text = reader.Xml.ReadContentAsString();
			IEnumerable<string> enumerable = text.Split(XmlListReader.listSeparators, StringSplitOptions.RemoveEmptyEntries);
			this.enumerator = enumerable.GetEnumerator();
			this.atEnd = !this.enumerator.MoveNext();
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00028E94 File Offset: 0x00028294
		public string ReadString()
		{
			if (this.atEnd)
			{
				throw this.reader.CreateInvalidContentException(Resources.NotEnoughEntriesInXmlList, new object[0]);
			}
			string result = this.enumerator.Current;
			this.atEnd = !this.enumerator.MoveNext();
			return result;
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x00028EE4 File Offset: 0x000282E4
		public bool AtEnd
		{
			get
			{
				return this.atEnd;
			}
		}

		// Token: 0x040003A5 RID: 933
		private static char[] listSeparators = new char[]
		{
			' ',
			'\t',
			'\r',
			'\n'
		};

		// Token: 0x040003A6 RID: 934
		private IntermediateReader reader;

		// Token: 0x040003A7 RID: 935
		private IEnumerator<string> enumerator;

		// Token: 0x040003A8 RID: 936
		private bool atEnd;
	}
}
