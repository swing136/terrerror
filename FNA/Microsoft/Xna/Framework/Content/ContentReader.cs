using System;
using System.Collections.Generic;
using System.IO;
using MonoGame.Utilities;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000106 RID: 262
	public sealed class ContentReader : BinaryReader
	{
		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060016FF RID: 5887 RVA: 0x000392F0 File Offset: 0x000374F0
		public ContentManager ContentManager
		{
			get
			{
				return this.contentManager;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06001700 RID: 5888 RVA: 0x000392F8 File Offset: 0x000374F8
		public string AssetName
		{
			get
			{
				return this.assetName;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06001701 RID: 5889 RVA: 0x00039300 File Offset: 0x00037500
		internal ContentTypeReader[] TypeReaders
		{
			get
			{
				return this.typeReaders;
			}
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x00039308 File Offset: 0x00037508
		internal ContentReader(ContentManager manager, Stream stream, string assetName, int version, char platform, Action<IDisposable> recordDisposableObject) : base(stream)
		{
			this.recordDisposableObject = recordDisposableObject;
			this.contentManager = manager;
			this.assetName = assetName;
			this.version = version;
			this.platform = platform;
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x00039338 File Offset: 0x00037538
		public T ReadExternalReference<T>()
		{
			string text = this.ReadString();
			if (!string.IsNullOrEmpty(text))
			{
				return this.contentManager.Load<T>(FileHelpers.ResolveRelativePath(this.assetName, text));
			}
			return default(T);
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x00039378 File Offset: 0x00037578
		public Matrix ReadMatrix()
		{
			return new Matrix
			{
				M11 = this.ReadSingle(),
				M12 = this.ReadSingle(),
				M13 = this.ReadSingle(),
				M14 = this.ReadSingle(),
				M21 = this.ReadSingle(),
				M22 = this.ReadSingle(),
				M23 = this.ReadSingle(),
				M24 = this.ReadSingle(),
				M31 = this.ReadSingle(),
				M32 = this.ReadSingle(),
				M33 = this.ReadSingle(),
				M34 = this.ReadSingle(),
				M41 = this.ReadSingle(),
				M42 = this.ReadSingle(),
				M43 = this.ReadSingle(),
				M44 = this.ReadSingle()
			};
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x00039460 File Offset: 0x00037660
		public T ReadObject<T>()
		{
			return this.ReadObject<T>(default(T));
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x0003947C File Offset: 0x0003767C
		public T ReadObject<T>(ContentTypeReader typeReader)
		{
			T result = (T)((object)typeReader.Read(this, default(T)));
			this.RecordDisposable<T>(result);
			return result;
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x000394AC File Offset: 0x000376AC
		public T ReadObject<T>(T existingInstance)
		{
			return this.InnerReadObject<T>(existingInstance);
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x000394B8 File Offset: 0x000376B8
		public T ReadObject<T>(ContentTypeReader typeReader, T existingInstance)
		{
			if (!typeReader.TargetType.IsValueType)
			{
				return this.ReadObject<T>(existingInstance);
			}
			T result = (T)((object)typeReader.Read(this, existingInstance));
			this.RecordDisposable<T>(result);
			return result;
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x000394F8 File Offset: 0x000376F8
		public Quaternion ReadQuaternion()
		{
			return new Quaternion
			{
				X = this.ReadSingle(),
				Y = this.ReadSingle(),
				Z = this.ReadSingle(),
				W = this.ReadSingle()
			};
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x00039544 File Offset: 0x00037744
		public T ReadRawObject<T>()
		{
			return this.ReadRawObject<T>(default(T));
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x00039560 File Offset: 0x00037760
		public T ReadRawObject<T>(ContentTypeReader typeReader)
		{
			return this.ReadRawObject<T>(typeReader, default(T));
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x00039580 File Offset: 0x00037780
		public T ReadRawObject<T>(T existingInstance)
		{
			Type typeFromHandle = typeof(T);
			foreach (ContentTypeReader contentTypeReader in this.typeReaders)
			{
				if (contentTypeReader.TargetType == typeFromHandle)
				{
					return this.ReadRawObject<T>(contentTypeReader, existingInstance);
				}
			}
			throw new NotSupportedException();
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x000395CD File Offset: 0x000377CD
		public T ReadRawObject<T>(ContentTypeReader typeReader, T existingInstance)
		{
			return (T)((object)typeReader.Read(this, existingInstance));
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x000395E4 File Offset: 0x000377E4
		public void ReadSharedResource<T>(Action<T> fixup)
		{
			int num = this.Read7BitEncodedInt();
			if (num > 0)
			{
				this.sharedResourceFixups[num - 1].Add(delegate(object v)
				{
					if (!(v is T))
					{
						throw new ContentLoadException(string.Format("Error loading shared resource. Expected type {0}, received type {1}", typeof(T).Name, v.GetType().Name));
					}
					fixup((T)((object)v));
				});
			}
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x00039624 File Offset: 0x00037824
		public Vector2 ReadVector2()
		{
			return new Vector2
			{
				X = this.ReadSingle(),
				Y = this.ReadSingle()
			};
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x00039654 File Offset: 0x00037854
		public Vector3 ReadVector3()
		{
			return new Vector3
			{
				X = this.ReadSingle(),
				Y = this.ReadSingle(),
				Z = this.ReadSingle()
			};
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x00039694 File Offset: 0x00037894
		public Vector4 ReadVector4()
		{
			return new Vector4
			{
				X = this.ReadSingle(),
				Y = this.ReadSingle(),
				Z = this.ReadSingle(),
				W = this.ReadSingle()
			};
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x000396E0 File Offset: 0x000378E0
		public Color ReadColor()
		{
			return new Color
			{
				R = this.ReadByte(),
				G = this.ReadByte(),
				B = this.ReadByte(),
				A = this.ReadByte()
			};
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x0003972A File Offset: 0x0003792A
		internal object ReadAsset<T>()
		{
			this.InitializeTypeReaders();
			object result = this.ReadObject<T>();
			this.ReadSharedResources();
			return result;
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x00039744 File Offset: 0x00037944
		internal void InitializeTypeReaders()
		{
			this.typeReaderManager = new ContentTypeReaderManager();
			this.typeReaders = this.typeReaderManager.LoadAssetReaders(this);
			this.sharedResourceCount = this.Read7BitEncodedInt();
			this.sharedResources = new object[this.sharedResourceCount];
			this.sharedResourceFixups = new List<Action<object>>[this.sharedResourceCount];
			for (int i = 0; i < this.sharedResourceCount; i++)
			{
				this.sharedResourceFixups[i] = new List<Action<object>>();
			}
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x000397BC File Offset: 0x000379BC
		internal void ReadSharedResources()
		{
			for (int i = 0; i < this.sharedResourceCount; i++)
			{
				this.sharedResources[i] = this.InnerReadObject<object>(null);
			}
			for (int j = 0; j < this.sharedResourceCount; j++)
			{
				object obj = this.sharedResources[j];
				foreach (Action<object> action in this.sharedResourceFixups[j])
				{
					action(obj);
				}
			}
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x0003984C File Offset: 0x00037A4C
		internal new int Read7BitEncodedInt()
		{
			return base.Read7BitEncodedInt();
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x00039854 File Offset: 0x00037A54
		internal BoundingSphere ReadBoundingSphere()
		{
			Vector3 center = this.ReadVector3();
			float radius = this.ReadSingle();
			return new BoundingSphere(center, radius);
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x00039874 File Offset: 0x00037A74
		private T InnerReadObject<T>(T existingInstance)
		{
			int num = this.Read7BitEncodedInt();
			if (num == 0)
			{
				return existingInstance;
			}
			if (num > this.typeReaders.Length)
			{
				throw new ContentLoadException("Incorrect type reader index found!");
			}
			T result = (T)((object)this.typeReaders[num - 1].Read(this, default(T)));
			this.RecordDisposable<T>(result);
			return result;
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x000398D0 File Offset: 0x00037AD0
		private void RecordDisposable<T>(T result)
		{
			IDisposable disposable = result as IDisposable;
			if (disposable == null)
			{
				return;
			}
			if (this.recordDisposableObject != null)
			{
				this.recordDisposableObject(disposable);
				return;
			}
			this.contentManager.RecordDisposable(disposable);
		}

		// Token: 0x04000AAC RID: 2732
		internal int version;

		// Token: 0x04000AAD RID: 2733
		internal char platform;

		// Token: 0x04000AAE RID: 2734
		private ContentManager contentManager;

		// Token: 0x04000AAF RID: 2735
		private Action<IDisposable> recordDisposableObject;

		// Token: 0x04000AB0 RID: 2736
		private ContentTypeReaderManager typeReaderManager;

		// Token: 0x04000AB1 RID: 2737
		private ContentTypeReader[] typeReaders;

		// Token: 0x04000AB2 RID: 2738
		private string assetName;

		// Token: 0x04000AB3 RID: 2739
		private int sharedResourceCount;

		// Token: 0x04000AB4 RID: 2740
		private object[] sharedResources;

		// Token: 0x04000AB5 RID: 2741
		private List<Action<object>>[] sharedResourceFixups;
	}
}
