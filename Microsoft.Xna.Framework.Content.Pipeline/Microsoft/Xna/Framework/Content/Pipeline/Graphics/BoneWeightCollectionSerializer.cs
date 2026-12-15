using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000B8 RID: 184
	[ContentTypeSerializer]
	internal class BoneWeightCollectionSerializer : CollectionSerializer<List<BoneWeightCollection>, BoneWeightCollection>
	{
		// Token: 0x060003DC RID: 988 RVA: 0x00016368 File Offset: 0x00015768
		protected internal override void Serialize(IntermediateWriter output, List<BoneWeightCollection> value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (value.Count == 0)
			{
				return;
			}
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (BoneWeightCollection boneWeightCollection in value)
			{
				if (boneWeightCollection != null)
				{
					foreach (BoneWeight boneWeight in boneWeightCollection)
					{
						string boneName = boneWeight.BoneName;
						if (!dictionary.ContainsKey(boneName))
						{
							if (dictionary.Count == 0)
							{
								output.Xml.WriteStartElement("Bones");
							}
							output.Xml.WriteElementString("Bone", boneName);
							dictionary.Add(boneName, dictionary.Count);
						}
					}
				}
			}
			if (dictionary.Count > 0)
			{
				output.Xml.WriteEndElement();
			}
			output.Xml.WriteStartElement("Weights");
			for (int i = 0; i < value.Count; i++)
			{
				BoneWeightCollection boneWeightCollection2 = value[i];
				if (boneWeightCollection2 == null)
				{
					output.Xml.WriteString("Null");
				}
				else if (boneWeightCollection2.Count == 0)
				{
					output.Xml.WriteString("None");
				}
				else
				{
					for (int j = 0; j < boneWeightCollection2.Count; j++)
					{
						BoneWeight boneWeight2 = boneWeightCollection2[j];
						output.Xml.WriteValue(dictionary[boneWeight2.BoneName]);
						output.Xml.WriteWhitespace(" ");
						output.Xml.WriteValue(boneWeight2.Weight);
						if (j < boneWeightCollection2.Count - 1)
						{
							output.Xml.WriteWhitespace(" ");
						}
					}
				}
				if (i < value.Count - 1)
				{
					output.Xml.WriteString(' ' + "/" + ' ');
				}
			}
			output.Xml.WriteEndElement();
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00016594 File Offset: 0x00015994
		protected internal override List<BoneWeightCollection> Deserialize(IntermediateReader input, ContentSerializerAttribute format, List<BoneWeightCollection> existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			List<BoneWeightCollection> list = existingInstance;
			if (list == null)
			{
				list = new List<BoneWeightCollection>();
			}
			List<string> list2 = new List<string>();
			if (input.MoveToElement("Bones"))
			{
				input.Xml.ReadStartElement();
				while (input.MoveToElement("Bone"))
				{
					list2.Add(input.Xml.ReadElementContentAsString());
				}
				input.Xml.ReadEndElement();
			}
			if (input.MoveToElement("Weights"))
			{
				input.Xml.ReadStartElement();
				XmlListReader xmlListReader = new XmlListReader(input);
				BoneWeightCollection boneWeightCollection = null;
				while (!xmlListReader.AtEnd)
				{
					string text = xmlListReader.ReadString();
					if (text == "Null")
					{
						list.Add(null);
					}
					else if (text == "None")
					{
						list.Add(new BoneWeightCollection());
					}
					else if (text == "/")
					{
						boneWeightCollection = null;
					}
					else
					{
						if (boneWeightCollection == null)
						{
							boneWeightCollection = new BoneWeightCollection();
							list.Add(boneWeightCollection);
						}
						int index = XmlConvert.ToInt32(text);
						float weight = XmlConvert.ToSingle(xmlListReader.ReadString());
						boneWeightCollection.Add(new BoneWeight(list2[index], weight));
					}
				}
				input.Xml.ReadEndElement();
			}
			return list;
		}

		// Token: 0x0400024C RID: 588
		private const string xmlNull = "Null";

		// Token: 0x0400024D RID: 589
		private const string xmlNone = "None";

		// Token: 0x0400024E RID: 590
		private const string xmlSeparator = "/";
	}
}
