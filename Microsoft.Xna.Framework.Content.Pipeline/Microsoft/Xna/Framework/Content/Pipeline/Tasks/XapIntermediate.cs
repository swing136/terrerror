using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Tasks
{
	// Token: 0x0200009E RID: 158
	internal class XapIntermediate
	{
		// Token: 0x06000347 RID: 839 RVA: 0x00014928 File Offset: 0x00013D28
		public void AddWaveBankSection(string waveBankName, string sectionBody)
		{
			this.sections.Add(new XapIntermediate.WaveBankSection(waveBankName, sectionBody));
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00014948 File Offset: 0x00013D48
		public static XapIntermediate Load(string filename)
		{
			XapIntermediate xapIntermediate = new XapIntermediate();
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader xmlReader = XmlReader.Create(filename))
			{
				xmlDocument.Load(xmlReader);
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("Sections/WaveBank");
				xapIntermediate.sections = new List<XapIntermediate.WaveBankSection>(xmlNodeList.Count);
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					xapIntermediate.sections.Add(new XapIntermediate.WaveBankSection(xmlNode.Attributes["Name"].Value, xmlNode.InnerText));
				}
			}
			return xapIntermediate;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00014A34 File Offset: 0x00013E34
		public void Save(string filename)
		{
			using (XmlWriter xmlWriter = XmlWriter.Create(filename, new XmlWriterSettings
			{
				Indent = true
			}))
			{
				xmlWriter.WriteStartDocument();
				xmlWriter.WriteStartElement("Sections");
				foreach (XapIntermediate.WaveBankSection waveBankSection in this.sections)
				{
					xmlWriter.WriteStartElement("WaveBank");
					xmlWriter.WriteAttributeString("Name", waveBankSection.name);
					xmlWriter.WriteString(waveBankSection.sectionBody);
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndDocument();
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00014B10 File Offset: 0x00013F10
		public bool Equals(XapIntermediate other)
		{
			if (other.sections.Count != this.sections.Count)
			{
				return false;
			}
			for (int i = 0; i < this.sections.Count; i++)
			{
				if (string.Compare(this.sections[i].sectionBody, other.sections[i].sectionBody, true, CultureInfo.CurrentCulture) != 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0400021B RID: 539
		private List<XapIntermediate.WaveBankSection> sections = new List<XapIntermediate.WaveBankSection>();

		// Token: 0x0200009F RID: 159
		private class WaveBankSection
		{
			// Token: 0x0600034C RID: 844 RVA: 0x00014BA0 File Offset: 0x00013FA0
			public WaveBankSection(string name, string sectionBody)
			{
				this.name = name;
				this.sectionBody = sectionBody;
			}

			// Token: 0x0400021C RID: 540
			public string name;

			// Token: 0x0400021D RID: 541
			public string sectionBody;
		}
	}
}
