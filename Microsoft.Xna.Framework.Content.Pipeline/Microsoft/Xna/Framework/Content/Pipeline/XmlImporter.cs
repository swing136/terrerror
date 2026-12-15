using System;
using System.Xml;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000EF RID: 239
	[LocalizedContentImporter("XmlImporterDisplayName", ".xml")]
	public class XmlImporter : ContentImporter<object>
	{
		// Token: 0x060005A1 RID: 1441 RVA: 0x0001D5F4 File Offset: 0x0001C9F4
		public override object Import(string filename, ContentImporterContext context)
		{
			object result;
			using (XmlReader xmlReader = XmlReader.Create(filename))
			{
				result = IntermediateSerializer.Deserialize<object>(xmlReader, filename);
			}
			return result;
		}
	}
}
