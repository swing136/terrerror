using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000167 RID: 359
	public sealed class IntermediateReader
	{
		// Token: 0x0600084A RID: 2122 RVA: 0x0002910C File Offset: 0x0002850C
		internal IntermediateReader(IntermediateSerializer serializer, XmlReader xmlReader, Uri baseUri)
		{
			this.serializer = serializer;
			this.xmlReader = xmlReader;
			this.baseUri = baseUri;
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x0002914C File Offset: 0x0002854C
		public IntermediateSerializer Serializer
		{
			get
			{
				return this.serializer;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x00029160 File Offset: 0x00028560
		public XmlReader Xml
		{
			get
			{
				return this.xmlReader;
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00029174 File Offset: 0x00028574
		public T ReadObject<T>(ContentSerializerAttribute format)
		{
			return this.ReadObjectInternal<T>(format, this.Serializer.GetTypeSerializer(typeof(T)), null);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x000291A0 File Offset: 0x000285A0
		public T ReadObject<T>(ContentSerializerAttribute format, T existingInstance)
		{
			return this.ReadObjectInternal<T>(format, this.Serializer.GetTypeSerializer(typeof(T)), existingInstance);
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x000291D0 File Offset: 0x000285D0
		public T ReadObject<T>(ContentSerializerAttribute format, ContentTypeSerializer typeSerializer)
		{
			return this.ReadObjectInternal<T>(format, typeSerializer, null);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x000291E8 File Offset: 0x000285E8
		public T ReadObject<T>(ContentSerializerAttribute format, ContentTypeSerializer typeSerializer, T existingInstance)
		{
			return this.ReadObjectInternal<T>(format, typeSerializer, existingInstance);
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00029204 File Offset: 0x00028604
		private T ReadObjectInternal<T>(ContentSerializerAttribute format, ContentTypeSerializer typeSerializer, object existingInstance)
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
				if (!this.MoveToElement(format.ElementName))
				{
					throw this.CreateInvalidContentException(Resources.ElementNotFound, new object[]
					{
						format.ElementName
					});
				}
				string attribute = this.Xml.GetAttribute("Null");
				if (attribute != null && XmlConvert.ToBoolean(attribute))
				{
					if (!format.AllowNull)
					{
						throw this.CreateInvalidContentException(Resources.NullElementNotAllowed, new object[]
						{
							format.ElementName
						});
					}
					this.Xml.Skip();
					return default(T);
				}
				else if (this.Xml.MoveToAttribute("Type"))
				{
					Type type = this.ReadTypeName();
					if (!typeSerializer.IsTargetType(type))
					{
						throw this.CreateInvalidContentException(Resources.WrongXmlType, new object[]
						{
							typeSerializer.TargetType,
							type
						});
					}
					typeSerializer = this.Serializer.GetTypeSerializer(type);
					this.Xml.MoveToElement();
				}
				else if (typeSerializer.TargetType == typeof(object))
				{
					throw this.CreateInvalidContentException(Resources.UnknownDeserializationType, new object[0]);
				}
			}
			return this.ReadRawObjectInternal<T>(format, typeSerializer, existingInstance);
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00029350 File Offset: 0x00028750
		public T ReadRawObject<T>(ContentSerializerAttribute format)
		{
			return this.ReadRawObjectInternal<T>(format, this.Serializer.GetTypeSerializer(typeof(T)), null);
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0002937C File Offset: 0x0002877C
		public T ReadRawObject<T>(ContentSerializerAttribute format, T existingInstance)
		{
			return this.ReadRawObjectInternal<T>(format, this.Serializer.GetTypeSerializer(typeof(T)), existingInstance);
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x000293AC File Offset: 0x000287AC
		public T ReadRawObject<T>(ContentSerializerAttribute format, ContentTypeSerializer typeSerializer)
		{
			return this.ReadRawObjectInternal<T>(format, typeSerializer, null);
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x000293C4 File Offset: 0x000287C4
		public T ReadRawObject<T>(ContentSerializerAttribute format, ContentTypeSerializer typeSerializer, T existingInstance)
		{
			return this.ReadRawObjectInternal<T>(format, typeSerializer, existingInstance);
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x000293E0 File Offset: 0x000287E0
		private T ReadRawObjectInternal<T>(ContentSerializerAttribute format, ContentTypeSerializer typeSerializer, object existingInstance)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (typeSerializer == null)
			{
				throw new ArgumentNullException("typeSerializer");
			}
			object obj;
			if (format.FlattenContent)
			{
				this.Xml.MoveToContent();
				obj = typeSerializer.Deserialize(this, format, existingInstance);
			}
			else
			{
				if (!this.MoveToElement(format.ElementName))
				{
					throw this.CreateInvalidContentException(Resources.ElementNotFound, new object[]
					{
						format.ElementName
					});
				}
				XmlReader xmlReader = this.xmlReader;
				if (this.Xml.IsEmptyElement)
				{
					this.xmlReader = FakeEmptyElementReader.Instance;
				}
				xmlReader.ReadStartElement();
				obj = typeSerializer.Deserialize(this, format, existingInstance);
				if (this.xmlReader == xmlReader)
				{
					this.xmlReader.ReadEndElement();
				}
				else
				{
					this.xmlReader = xmlReader;
				}
			}
			if (obj == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.DeserializerReturnedNull, new object[]
				{
					typeSerializer.GetType(),
					typeSerializer.TargetType
				}));
			}
			if (existingInstance != null && obj != existingInstance)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.DeserializerConstructedNewInstance, new object[]
				{
					typeSerializer.GetType(),
					typeSerializer.TargetType
				}));
			}
			if (!(obj is T))
			{
				throw this.CreateInvalidContentException(Resources.WrongXmlType, new object[]
				{
					typeof(T),
					obj.GetType()
				});
			}
			return (T)((object)obj);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0002954C File Offset: 0x0002894C
		public void ReadSharedResource<T>(ContentSerializerAttribute format, Action<T> fixup)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (fixup == null)
			{
				throw new ArgumentNullException("fixup");
			}
			string text;
			if (format.FlattenContent)
			{
				text = this.Xml.ReadContentAsString();
			}
			else
			{
				if (!this.MoveToElement(format.ElementName))
				{
					throw this.CreateInvalidContentException(Resources.ElementNotFound, new object[]
					{
						format.ElementName
					});
				}
				text = this.Xml.ReadElementContentAsString();
			}
			if (string.IsNullOrEmpty(text))
			{
				if (!format.AllowNull)
				{
					throw this.CreateInvalidContentException(Resources.NullElementNotAllowed, new object[]
					{
						format.ElementName
					});
				}
			}
			else
			{
				if (!this.sharedResourceFixups.ContainsKey(text))
				{
					this.sharedResourceFixups.Add(text, new List<Action<object>>());
				}
				this.sharedResourceFixups[text].Add(delegate(object value)
				{
					if (!(value is T))
					{
						throw this.CreateInvalidContentException(Resources.WrongSharedResourceType, new object[]
						{
							typeof(T),
							value.GetType()
						});
					}
					fixup((T)((object)value));
				});
			}
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00029650 File Offset: 0x00028A50
		internal void ReadSharedResources()
		{
			if (this.MoveToElement("Resources"))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				ContentSerializerAttribute contentSerializerAttribute = new ContentSerializerAttribute();
				contentSerializerAttribute.ElementName = "Resource";
				this.Xml.ReadStartElement();
				while (this.MoveToElement("Resource"))
				{
					string attribute = this.Xml.GetAttribute("ID");
					if (string.IsNullOrEmpty(attribute))
					{
						throw this.CreateInvalidContentException(Resources.MissingAttribute, new object[]
						{
							"ID"
						});
					}
					if (dictionary.ContainsKey(attribute))
					{
						throw this.CreateInvalidContentException(Resources.DuplicateID, new object[]
						{
							attribute
						});
					}
					object value = this.ReadObject<object>(contentSerializerAttribute);
					dictionary.Add(attribute, value);
				}
				this.Xml.ReadEndElement();
				using (Dictionary<string, List<Action<object>>>.Enumerator enumerator = this.sharedResourceFixups.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, List<Action<object>>> keyValuePair = enumerator.Current;
						object obj;
						if (!dictionary.TryGetValue(keyValuePair.Key, out obj))
						{
							throw this.CreateInvalidContentException(Resources.MissingResource, new object[]
							{
								keyValuePair.Key
							});
						}
						foreach (Action<object> action in keyValuePair.Value)
						{
							action(obj);
						}
					}
					return;
				}
			}
			if (this.sharedResourceFixups.Count > 0)
			{
				throw this.CreateInvalidContentException(Resources.ElementNotFound, new object[]
				{
					"Resources"
				});
			}
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00029814 File Offset: 0x00028C14
		public void ReadExternalReference<T>(ExternalReference<T> existingInstance)
		{
			if (existingInstance == null)
			{
				throw new ArgumentNullException("existingInstance");
			}
			if (!this.MoveToElement("Reference"))
			{
				return;
			}
			string text = this.Xml.ReadElementContentAsString();
			if (!string.IsNullOrEmpty(text))
			{
				IntermediateReader.ExternalReferenceFixup item;
				item.ID = text;
				item.TargetType = typeof(T);
				item.Fixup = delegate(string filename)
				{
					existingInstance.Filename = filename;
				};
				this.externalReferenceFixups.Add(item);
			}
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x000298A4 File Offset: 0x00028CA4
		internal void ReadExternalReferences()
		{
			if (this.MoveToElement("ExternalReferences"))
			{
				Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				this.Xml.ReadStartElement();
				while (this.MoveToElement("ExternalReference"))
				{
					string attribute = this.Xml.GetAttribute("ID");
					if (string.IsNullOrEmpty(attribute))
					{
						throw this.CreateInvalidContentException(Resources.MissingAttribute, new object[]
						{
							"ID"
						});
					}
					if (dictionary.ContainsKey(attribute))
					{
						throw this.CreateInvalidContentException(Resources.DuplicateID, new object[]
						{
							attribute
						});
					}
					if (!this.Xml.MoveToAttribute("TargetType"))
					{
						throw this.CreateInvalidContentException(Resources.MissingAttribute, new object[]
						{
							"TargetType"
						});
					}
					dictionary.Add(attribute, this.ReadTypeName());
					this.Xml.MoveToElement();
					string filename = this.Xml.ReadElementString();
					string absolutePath = PathUtils.GetAbsolutePath(this.baseUri, filename);
					dictionary2.Add(attribute, absolutePath);
				}
				this.Xml.ReadEndElement();
				using (List<IntermediateReader.ExternalReferenceFixup>.Enumerator enumerator = this.externalReferenceFixups.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IntermediateReader.ExternalReferenceFixup externalReferenceFixup = enumerator.Current;
						if (!dictionary.ContainsKey(externalReferenceFixup.ID))
						{
							throw this.CreateInvalidContentException(Resources.MissingExternalReference, new object[]
							{
								externalReferenceFixup.ID
							});
						}
						if (dictionary[externalReferenceFixup.ID] != externalReferenceFixup.TargetType)
						{
							throw this.CreateInvalidContentException(Resources.WrongExternalReferenceType, new object[]
							{
								externalReferenceFixup.ID
							});
						}
						externalReferenceFixup.Fixup(dictionary2[externalReferenceFixup.ID]);
					}
					return;
				}
			}
			if (this.externalReferenceFixups.Count > 0)
			{
				throw this.CreateInvalidContentException(Resources.ElementNotFound, new object[]
				{
					"ExternalReferences"
				});
			}
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00029AC8 File Offset: 0x00028EC8
		public Type ReadTypeName()
		{
			string typeName = this.Xml.ReadContentAsString();
			return this.Serializer.typeNameHelper.ParseTypeName(this.Xml, typeName);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00029AF8 File Offset: 0x00028EF8
		public bool MoveToElement(string elementName)
		{
			if (string.IsNullOrEmpty(elementName))
			{
				throw new ArgumentException(Resources.NullElementName);
			}
			return this.Xml.MoveToContent() == XmlNodeType.Element && this.Xml.Name == elementName;
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00029B3C File Offset: 0x00028F3C
		internal Exception CreateInvalidContentException(string message, params object[] messageArgs)
		{
			return this.CreateInvalidContentException(null, message, messageArgs);
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00029B54 File Offset: 0x00028F54
		internal Exception CreateInvalidContentException(Exception innerException, string message, params object[] messageArgs)
		{
			ContentIdentity contentIdentity = new ContentIdentity();
			if (this.baseUri != null)
			{
				contentIdentity.SourceFilename = this.baseUri.LocalPath;
			}
			else
			{
				contentIdentity.SourceFilename = this.Xml.BaseURI;
			}
			IXmlLineInfo xmlLineInfo = this.Xml as IXmlLineInfo;
			if (xmlLineInfo != null)
			{
				contentIdentity.FragmentIdentifier = string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[]
				{
					xmlLineInfo.LineNumber,
					xmlLineInfo.LinePosition
				});
			}
			string message2 = string.Format(CultureInfo.CurrentCulture, message, messageArgs);
			return new InvalidContentException(message2, contentIdentity, innerException);
		}

		// Token: 0x040003AD RID: 941
		private IntermediateSerializer serializer;

		// Token: 0x040003AE RID: 942
		private XmlReader xmlReader;

		// Token: 0x040003AF RID: 943
		private Uri baseUri;

		// Token: 0x040003B0 RID: 944
		private Dictionary<string, List<Action<object>>> sharedResourceFixups = new Dictionary<string, List<Action<object>>>();

		// Token: 0x040003B1 RID: 945
		private List<IntermediateReader.ExternalReferenceFixup> externalReferenceFixups = new List<IntermediateReader.ExternalReferenceFixup>();

		// Token: 0x02000168 RID: 360
		private struct ExternalReferenceFixup
		{
			// Token: 0x040003B2 RID: 946
			public string ID;

			// Token: 0x040003B3 RID: 947
			public Type TargetType;

			// Token: 0x040003B4 RID: 948
			public Action<string> Fixup;
		}
	}
}
