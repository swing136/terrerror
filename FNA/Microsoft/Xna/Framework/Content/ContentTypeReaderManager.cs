using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000146 RID: 326
	public sealed class ContentTypeReaderManager
	{
		// Token: 0x060017BD RID: 6077 RVA: 0x0003B8A4 File Offset: 0x00039AA4
		static ContentTypeReaderManager()
		{
			ContentTypeReaderManager.locker = new object();
			ContentTypeReaderManager.contentReadersCache = new Dictionary<Type, ContentTypeReader>(255);
			ContentTypeReaderManager.regex = new Regex(", (Microsoft.Xna.Framework.Graphics|Microsoft.Xna.Framework.Video|Microsoft.Xna.Framework|MonoGame.Framework), Version=.+?, Culture=.+?, PublicKeyToken=[^\\]]+", RegexOptions.Compiled);
			ContentTypeReaderManager.regexReplacement = string.Format(", {0}", typeof(ContentTypeReaderManager).Assembly.FullName);
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x0003B90D File Offset: 0x00039B0D
		internal ContentTypeReaderManager()
		{
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x0003B918 File Offset: 0x00039B18
		public ContentTypeReader GetTypeReader(Type targetType)
		{
			ContentTypeReader result;
			if (this.contentReaders.TryGetValue(targetType, out result))
			{
				return result;
			}
			Type type = Type.GetType(ContentTypeReaderManager.PrepareType(targetType.FullName), false);
			if (type != null && this.contentReaders.TryGetValue(type, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x0003B968 File Offset: 0x00039B68
		internal ContentTypeReader[] LoadAssetReaders(ContentReader reader)
		{
			if (ContentTypeReaderManager.falseflag)
			{
				new ByteReader();
				new SByteReader();
				new DateTimeReader();
				new DecimalReader();
				new BoundingSphereReader();
				new BoundingFrustumReader();
				new RayReader();
				new ListReader<char>();
				new ListReader<Rectangle>();
				new ArrayReader<Rectangle>();
				new ListReader<Vector3>();
				new ListReader<StringReader>();
				new ListReader<int>();
				new SpriteFontReader();
				new Texture2DReader();
				new CharReader();
				new RectangleReader();
				new StringReader();
				new Vector2Reader();
				new Vector3Reader();
				new Vector4Reader();
				new CurveReader();
				new IndexBufferReader();
				new BoundingBoxReader();
				new MatrixReader();
				new BasicEffectReader();
				new VertexBufferReader();
				new AlphaTestEffectReader();
				new EnumReader<SpriteEffects>();
				new ArrayReader<float>();
				new ArrayReader<Vector2>();
				new ListReader<Vector2>();
				new ArrayReader<Matrix>();
				new EnumReader<Blend>();
				new NullableReader<Rectangle>();
				new EffectMaterialReader();
				new ExternalReferenceReader();
				new SoundEffectReader();
				new SongReader();
				new ModelReader();
				new Int32Reader();
			}
			int num = reader.Read7BitEncodedInt();
			ContentTypeReader[] array = new ContentTypeReader[num];
			BitArray bitArray = new BitArray(num);
			this.contentReaders = new Dictionary<Type, ContentTypeReader>(num);
			object obj = ContentTypeReaderManager.locker;
			lock (obj)
			{
				for (int i = 0; i < num; i++)
				{
					string text = reader.ReadString();
					Func<ContentTypeReader> func;
					if (ContentTypeReaderManager.typeCreators.TryGetValue(text, out func))
					{
						array[i] = func();
						bitArray[i] = true;
					}
					else
					{
						string text2 = text;
						text2 = ContentTypeReaderManager.PrepareType(text2);
						Type type = Type.GetType(text2);
						if (!(type != null))
						{
							throw new ContentLoadException(string.Concat(new string[]
							{
								"Could not find ContentTypeReader Type. Please ensure the name of the Assembly that contains the Type matches the assembly in the full type name: ",
								text,
								" (",
								text2,
								")"
							}));
						}
						ContentTypeReader contentTypeReader;
						if (!ContentTypeReaderManager.contentReadersCache.TryGetValue(type, out contentTypeReader))
						{
							try
							{
								contentTypeReader = (type.GetDefaultConstructor().Invoke(null) as ContentTypeReader);
							}
							catch (TargetInvocationException innerException)
							{
								throw new InvalidOperationException("Failed to get default constructor for ContentTypeReader. To work around, add a creation function to ContentTypeReaderManager.AddTypeCreator() with the following failed type string: " + text, innerException);
							}
							catch (NullReferenceException innerException2)
							{
								throw new InvalidOperationException("Failed to get default constructor for ContentTypeReader. If you're using .NET Native AOT, ensure your rd.xml contains the following type: " + text, innerException2);
							}
							bitArray[i] = true;
							ContentTypeReaderManager.contentReadersCache.Add(type, contentTypeReader);
						}
						array[i] = contentTypeReader;
					}
					if (array[i].TargetType != null)
					{
						this.contentReaders.Add(array[i].TargetType, array[i]);
					}
					reader.ReadInt32();
				}
				for (int j = 0; j < array.Length; j++)
				{
					if (bitArray.Get(j))
					{
						array[j].Initialize(this);
					}
				}
			}
			return array;
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x0003BC64 File Offset: 0x00039E64
		internal static void AddTypeCreator(string typeString, Func<ContentTypeReader> createFunction)
		{
			if (!ContentTypeReaderManager.typeCreators.ContainsKey(typeString))
			{
				ContentTypeReaderManager.typeCreators.Add(typeString, createFunction);
			}
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x0003BC7F File Offset: 0x00039E7F
		internal static void ClearTypeCreators()
		{
			ContentTypeReaderManager.typeCreators.Clear();
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x0003BC8B File Offset: 0x00039E8B
		private static string PrepareType(string type)
		{
			return ContentTypeReaderManager.regex.Replace(type, ContentTypeReaderManager.regexReplacement);
		}

		// Token: 0x04000ACD RID: 2765
		private Dictionary<Type, ContentTypeReader> contentReaders;

		// Token: 0x04000ACE RID: 2766
		private static readonly object locker;

		// Token: 0x04000ACF RID: 2767
		private static readonly Dictionary<Type, ContentTypeReader> contentReadersCache;

		// Token: 0x04000AD0 RID: 2768
		private static readonly Regex regex;

		// Token: 0x04000AD1 RID: 2769
		private static readonly string regexReplacement;

		// Token: 0x04000AD2 RID: 2770
		private static bool falseflag = false;

		// Token: 0x04000AD3 RID: 2771
		private static Dictionary<string, Func<ContentTypeReader>> typeCreators = new Dictionary<string, Func<ContentTypeReader>>();
	}
}
