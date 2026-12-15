using System;
using System.IO;
using System.Xml;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000ED RID: 237
	[LocalizedContentImporter("FontDescriptionImporterDisplayName", ".spritefont", DefaultProcessor = "FontDescriptionProcessor")]
	public class FontDescriptionImporter : ContentImporter<FontDescription>
	{
		// Token: 0x0600059A RID: 1434 RVA: 0x0001D1E8 File Offset: 0x0001C5E8
		public override FontDescription Import(string filename, ContentImporterContext context)
		{
			FontDescription fontDescription = null;
			using (XmlReader xmlReader = XmlReader.Create(filename))
			{
				fontDescription = IntermediateSerializer.Deserialize<FontDescription>(xmlReader, filename);
			}
			fontDescription.Identity = new ContentIdentity(new FileInfo(filename).FullName, "FontDescriptionImporter");
			return fontDescription;
		}
	}
}
