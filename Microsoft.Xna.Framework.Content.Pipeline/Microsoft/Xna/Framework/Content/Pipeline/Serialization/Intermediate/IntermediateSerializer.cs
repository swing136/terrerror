using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000169 RID: 361
	public sealed class IntermediateSerializer
	{
		// Token: 0x0600085F RID: 2143 RVA: 0x00029BF8 File Offset: 0x00028FF8
		private IntermediateSerializer()
		{
			foreach (ContentTypeSerializer serializer in this.typeSerializerFactory.Initialize())
			{
				this.AddTypeSerializer(serializer);
			}
			List<ContentTypeSerializer> list = new List<ContentTypeSerializer>(this.serializerInstances.Values);
			foreach (ContentTypeSerializer contentTypeSerializer in list)
			{
				contentTypeSerializer.Initialize(this);
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x00029CEC File Offset: 0x000290EC
		private static IntermediateSerializer SingletonInstance
		{
			get
			{
				if (IntermediateSerializer.singletonInstance == null)
				{
					IntermediateSerializer.singletonInstance = new IntermediateSerializer();
				}
				return IntermediateSerializer.singletonInstance;
			}
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00029D10 File Offset: 0x00029110
		public static void Serialize<T>(XmlWriter output, T value, string referenceRelocationPath)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			Uri baseUri = IntermediateSerializer.RelocationPathToUri(referenceRelocationPath);
			IntermediateWriter intermediateWriter = new IntermediateWriter(IntermediateSerializer.SingletonInstance, output, baseUri);
			output.WriteStartElement("XnaContent");
			new XmlNamespaces(intermediateWriter).WriteNamespaces(value);
			ContentSerializerAttribute contentSerializerAttribute = new ContentSerializerAttribute();
			contentSerializerAttribute.ElementName = "Asset";
			intermediateWriter.WriteObject<object>(value, contentSerializerAttribute);
			intermediateWriter.WriteSharedResources();
			intermediateWriter.WriteExternalReferences();
			output.WriteEndElement();
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00029DA0 File Offset: 0x000291A0
		public static T Deserialize<T>(XmlReader input, string referenceRelocationPath)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			Uri baseUri = IntermediateSerializer.RelocationPathToUri(referenceRelocationPath);
			IntermediateReader intermediateReader = new IntermediateReader(IntermediateSerializer.SingletonInstance, input, baseUri);
			T result;
			try
			{
				if (!intermediateReader.MoveToElement("XnaContent"))
				{
					throw intermediateReader.CreateInvalidContentException(Resources.NotIntermediateXml, new object[0]);
				}
				input.ReadStartElement();
				T t = intermediateReader.ReadObject<T>(new ContentSerializerAttribute
				{
					ElementName = "Asset"
				});
				intermediateReader.ReadSharedResources();
				intermediateReader.ReadExternalReferences();
				input.ReadEndElement();
				result = t;
			}
			catch (XmlException ex)
			{
				throw intermediateReader.CreateInvalidContentException(ex, Resources.XmDeserializelException, new object[]
				{
					ex.Message
				});
			}
			catch (FormatException ex2)
			{
				throw intermediateReader.CreateInvalidContentException(ex2, Resources.XmDeserializelException, new object[]
				{
					ex2.Message
				});
			}
			catch (OverflowException ex3)
			{
				throw intermediateReader.CreateInvalidContentException(ex3, Resources.XmDeserializelException, new object[]
				{
					ex3.Message
				});
			}
			catch (ArgumentException ex4)
			{
				throw intermediateReader.CreateInvalidContentException(ex4, Resources.XmDeserializelException, new object[]
				{
					ex4.Message
				});
			}
			return result;
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00029F28 File Offset: 0x00029328
		private static Uri RelocationPathToUri(string referenceRelocationPath)
		{
			if (referenceRelocationPath == null)
			{
				return null;
			}
			return PathUtils.GetAbsoluteUri(referenceRelocationPath);
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00029F40 File Offset: 0x00029340
		public ContentTypeSerializer GetTypeSerializer(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			ContentTypeSerializer contentTypeSerializer;
			if (!this.serializerInstances.TryGetValue(type, out contentTypeSerializer))
			{
				contentTypeSerializer = this.typeSerializerFactory.CreateSerializer(type);
				this.AddTypeSerializer(contentTypeSerializer);
				contentTypeSerializer.Initialize(this);
			}
			return contentTypeSerializer;
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00029F90 File Offset: 0x00029390
		private void AddTypeSerializer(ContentTypeSerializer serializer)
		{
			if (this.serializerInstances.ContainsKey(serializer.TargetType))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.DuplicateTypeHandler, new object[]
				{
					typeof(ContentTypeSerializer).Name,
					serializer.GetType().AssemblyQualifiedName,
					this.serializerInstances[serializer.TargetType].GetType().AssemblyQualifiedName,
					serializer.TargetType
				}));
			}
			if (serializer.XmlTypeName != null)
			{
				this.typeNameHelper.AddXmlTypeName(serializer);
			}
			this.serializerInstances.Add(serializer.TargetType, serializer);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x0002A03C File Offset: 0x0002943C
		internal CollectionHelper GetCollectionHelper(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			CollectionHelper collectionHelper;
			if (!this.collectionHelpers.TryGetValue(type, out collectionHelper))
			{
				collectionHelper = new CollectionHelper(this, type);
				this.collectionHelpers[type] = collectionHelper;
			}
			return collectionHelper;
		}

		// Token: 0x040003B5 RID: 949
		private static IntermediateSerializer singletonInstance;

		// Token: 0x040003B6 RID: 950
		private ContentTypeSerializerFactory typeSerializerFactory = new ContentTypeSerializerFactory();

		// Token: 0x040003B7 RID: 951
		private Dictionary<Type, ContentTypeSerializer> serializerInstances = new Dictionary<Type, ContentTypeSerializer>();

		// Token: 0x040003B8 RID: 952
		internal TypeNameHelper typeNameHelper = new TypeNameHelper();

		// Token: 0x040003B9 RID: 953
		private Dictionary<Type, CollectionHelper> collectionHelpers = new Dictionary<Type, CollectionHelper>();
	}
}
