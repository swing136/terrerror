using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200016A RID: 362
	public sealed class IntermediateWriter
	{
		// Token: 0x06000867 RID: 2151 RVA: 0x0002A084 File Offset: 0x00029484
		internal IntermediateWriter(IntermediateSerializer serializer, XmlWriter xmlWriter, Uri baseUri)
		{
			this.serializer = serializer;
			this.xmlWriter = xmlWriter;
			this.baseUri = baseUri;
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x0002A0E4 File Offset: 0x000294E4
		public IntermediateSerializer Serializer
		{
			get
			{
				return this.serializer;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x0002A0F8 File Offset: 0x000294F8
		public XmlWriter Xml
		{
			get
			{
				return this.xmlWriter;
			}
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0002A10C File Offset: 0x0002950C
		public void WriteObject<T>(T value, ContentSerializerAttribute format)
		{
			this.WriteObject<T>(value, format, this.Serializer.GetTypeSerializer(typeof(T)));
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0002A138 File Offset: 0x00029538
		public void WriteObject<T>(T value, ContentSerializerAttribute format, ContentTypeSerializer typeSerializer)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (typeSerializer == null)
			{
				throw new ArgumentNullException("typeSerializer");
			}
			if (!format.FlattenContent)
			{
				if (string.IsNullOrEmpty(format.ElementName))
				{
					throw new ArgumentException(Resources.NullElementName);
				}
				this.Xml.WriteStartElement(format.ElementName);
			}
			if (value == null)
			{
				if (format.FlattenContent)
				{
					throw new InvalidOperationException(Resources.CantWriteNullInFlattenContentMode);
				}
				this.Xml.WriteAttributeString("Null", "true");
			}
			else
			{
				Type type = value.GetType();
				if (type.IsSubclassOf(typeof(Type)))
				{
					type = typeof(Type);
				}
				if (type != typeSerializer.BoxedTargetType)
				{
					if (format.FlattenContent)
					{
						throw new InvalidOperationException(Resources.CantWriteDynamicTypesInFlattenContentMode);
					}
					typeSerializer = this.Serializer.GetTypeSerializer(type);
					this.Xml.WriteStartAttribute("Type");
					this.WriteTypeName(typeSerializer.TargetType);
					this.Xml.WriteEndAttribute();
				}
				if (this.recurseDetector.ContainsKey(value))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.FoundCyclicReference, new object[]
					{
						value
					}));
				}
				this.recurseDetector.Add(value, true);
				typeSerializer.Serialize(this, value, format);
				this.recurseDetector.Remove(value);
			}
			if (!format.FlattenContent)
			{
				this.Xml.WriteEndElement();
			}
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0002A2C8 File Offset: 0x000296C8
		public void WriteRawObject<T>(T value, ContentSerializerAttribute format)
		{
			this.WriteRawObject<T>(value, format, this.Serializer.GetTypeSerializer(typeof(T)));
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0002A2F4 File Offset: 0x000296F4
		public void WriteRawObject<T>(T value, ContentSerializerAttribute format, ContentTypeSerializer typeSerializer)
		{
			if (value == null)
			{
				throw new ArgumentException("value");
			}
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (typeSerializer == null)
			{
				throw new ArgumentNullException("typeSerializer");
			}
			if (!format.FlattenContent)
			{
				if (string.IsNullOrEmpty(format.ElementName))
				{
					throw new ArgumentException(Resources.NullElementName);
				}
				this.Xml.WriteStartElement(format.ElementName);
			}
			typeSerializer.Serialize(this, value, format);
			if (!format.FlattenContent)
			{
				this.Xml.WriteEndElement();
			}
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0002A384 File Offset: 0x00029784
		public void WriteSharedResource<T>(T value, ContentSerializerAttribute format)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (!format.FlattenContent)
			{
				if (string.IsNullOrEmpty(format.ElementName))
				{
					throw new ArgumentException(Resources.NullElementName);
				}
				this.Xml.WriteStartElement(format.ElementName);
			}
			if (value != null)
			{
				string text;
				if (!this.sharedResourceNames.TryGetValue(value, out text))
				{
					text = "#Resource" + (this.sharedResourceNames.Count + 1).ToString(CultureInfo.InvariantCulture);
					this.sharedResourceNames.Add(value, text);
					this.sharedResources.Enqueue(value);
				}
				this.Xml.WriteString(text);
			}
			if (!format.FlattenContent)
			{
				this.Xml.WriteEndElement();
			}
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0002A454 File Offset: 0x00029854
		internal void WriteSharedResources()
		{
			if (this.sharedResources.Count > 0)
			{
				this.Xml.WriteStartElement("Resources");
				ContentSerializerAttribute contentSerializerAttribute = new ContentSerializerAttribute();
				contentSerializerAttribute.ElementName = "Resource";
				contentSerializerAttribute.FlattenContent = true;
				while (this.sharedResources.Count > 0)
				{
					object obj = this.sharedResources.Dequeue();
					Type type = obj.GetType();
					ContentTypeSerializer typeSerializer = this.Serializer.GetTypeSerializer(type);
					this.Xml.WriteStartElement("Resource");
					this.Xml.WriteAttributeString("ID", this.sharedResourceNames[obj]);
					this.Xml.WriteStartAttribute("Type");
					this.WriteTypeName(type);
					this.Xml.WriteEndAttribute();
					this.WriteRawObject<object>(obj, contentSerializerAttribute, typeSerializer);
					this.Xml.WriteEndElement();
				}
				this.Xml.WriteEndElement();
			}
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0002A540 File Offset: 0x00029940
		public void WriteExternalReference<T>(ExternalReference<T> value)
		{
			if (value == null || value.Filename == null)
			{
				return;
			}
			string relativePath = PathUtils.GetRelativePath(this.baseUri, value.Filename);
			string text = null;
			foreach (IntermediateWriter.ExternalReference externalReference in this.externalReferences)
			{
				if (externalReference.TargetType == typeof(T) && externalReference.Filename == relativePath)
				{
					text = externalReference.ID;
					break;
				}
			}
			if (text == null)
			{
				text = "#External" + (this.externalReferences.Count + 1).ToString(CultureInfo.InvariantCulture);
				IntermediateWriter.ExternalReference item;
				item.TargetType = typeof(T);
				item.Filename = relativePath;
				item.ID = text;
				this.externalReferences.Add(item);
			}
			this.Xml.WriteElementString("Reference", text);
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0002A654 File Offset: 0x00029A54
		internal void WriteExternalReferences()
		{
			if (this.externalReferences.Count > 0)
			{
				this.Xml.WriteStartElement("ExternalReferences");
				foreach (IntermediateWriter.ExternalReference externalReference in this.externalReferences)
				{
					this.Xml.WriteStartElement("ExternalReference");
					this.Xml.WriteAttributeString("ID", externalReference.ID);
					this.Xml.WriteStartAttribute("TargetType");
					this.WriteTypeName(externalReference.TargetType);
					this.Xml.WriteEndAttribute();
					this.Xml.WriteString(externalReference.Filename);
					this.Xml.WriteEndElement();
				}
				this.Xml.WriteEndElement();
			}
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0002A748 File Offset: 0x00029B48
		public void WriteTypeName(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.Serializer.typeNameHelper.WriteTypeName(this.Xml, type);
		}

		// Token: 0x040003BA RID: 954
		private IntermediateSerializer serializer;

		// Token: 0x040003BB RID: 955
		private XmlWriter xmlWriter;

		// Token: 0x040003BC RID: 956
		private Uri baseUri;

		// Token: 0x040003BD RID: 957
		private Dictionary<object, bool> recurseDetector = new Dictionary<object, bool>(new ReferenceEqualityComparer<object>());

		// Token: 0x040003BE RID: 958
		private Dictionary<object, string> sharedResourceNames = new Dictionary<object, string>(new ReferenceEqualityComparer<object>());

		// Token: 0x040003BF RID: 959
		private Queue<object> sharedResources = new Queue<object>();

		// Token: 0x040003C0 RID: 960
		private List<IntermediateWriter.ExternalReference> externalReferences = new List<IntermediateWriter.ExternalReference>();

		// Token: 0x0200016B RID: 363
		private struct ExternalReference
		{
			// Token: 0x040003C1 RID: 961
			public Type TargetType;

			// Token: 0x040003C2 RID: 962
			public string Filename;

			// Token: 0x040003C3 RID: 963
			public string ID;
		}
	}
}
