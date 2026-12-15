using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Xna.Framework.Content.Pipeline.Interop;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200011D RID: 285
	public sealed class ContentWriter : BinaryWriter
	{
		// Token: 0x06000707 RID: 1799 RVA: 0x000246B0 File Offset: 0x00023AB0
		internal ContentWriter(ContentCompiler compiler, Stream output, TargetPlatform targetPlatform, GraphicsProfile targetProfile, bool compressContent, string rootDirectory, string referenceRelocationPath)
		{
			this.compiler = compiler;
			this.targetPlatform = targetPlatform;
			this.targetProfile = targetProfile;
			this.compressContent = compressContent;
			this.rootDirectory = rootDirectory;
			this.referenceRelocationPath = referenceRelocationPath;
			this.finalOutput = output;
			this.headerData = new MemoryStream();
			this.contentData = new MemoryStream();
			this.OutStream = this.contentData;
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x0002475C File Offset: 0x00023B5C
		public TargetPlatform TargetPlatform
		{
			get
			{
				return this.targetPlatform;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x00024770 File Offset: 0x00023B70
		public GraphicsProfile TargetProfile
		{
			get
			{
				return this.targetProfile;
			}
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00024784 File Offset: 0x00023B84
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this.headerData.Dispose();
					this.contentData.Dispose();
				}
			}
			finally
			{
				this.OutStream = this.contentData;
				base.Dispose(disposing);
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x000247DC File Offset: 0x00023BDC
		internal void FlushOutput()
		{
			this.WriteSharedResources();
			this.WriteHeader();
			this.WriteFinalOutput();
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000247FC File Offset: 0x00023BFC
		public void WriteObject<T>(T value)
		{
			if (value == null)
			{
				base.Write7BitEncodedInt(0);
				return;
			}
			int num;
			ContentTypeWriter typeWriter = this.GetTypeWriter(value.GetType(), out num);
			base.Write7BitEncodedInt(num + 1);
			if (this.recurseDetector.ContainsKey(value))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.FoundCyclicReference, new object[]
				{
					value
				}));
			}
			this.recurseDetector.Add(value, true);
			this.InvokeWriter<T>(value, typeWriter);
			this.recurseDetector.Remove(value);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000248A0 File Offset: 0x00023CA0
		public void WriteObject<T>(T value, ContentTypeWriter typeWriter)
		{
			if (typeWriter == null)
			{
				throw new ArgumentNullException("typeWriter");
			}
			if (typeWriter.TargetIsValueType)
			{
				this.InvokeWriter<T>(value, typeWriter);
				return;
			}
			this.WriteObject<T>(value);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x000248D4 File Offset: 0x00023CD4
		public void WriteRawObject<T>(T value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int num;
			ContentTypeWriter typeWriter = this.GetTypeWriter(typeof(T), out num);
			this.InvokeWriter<T>(value, typeWriter);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00024910 File Offset: 0x00023D10
		public void WriteRawObject<T>(T value, ContentTypeWriter typeWriter)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (typeWriter == null)
			{
				throw new ArgumentNullException("typeWriter");
			}
			this.InvokeWriter<T>(value, typeWriter);
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00024948 File Offset: 0x00023D48
		private void InvokeWriter<T>(T value, ContentTypeWriter writer)
		{
			ContentTypeWriter<T> contentTypeWriter = writer as ContentTypeWriter<T>;
			if (contentTypeWriter != null)
			{
				contentTypeWriter.Write(this, value);
				return;
			}
			writer.Write(this, value);
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00024978 File Offset: 0x00023D78
		private ContentTypeWriter GetTypeWriter(Type type, out int typeIndex)
		{
			if (this.typeTable.TryGetValue(type, out typeIndex))
			{
				return this.typeWriters[typeIndex];
			}
			IEnumerable<Type> enumerable;
			ContentTypeWriter typeWriter = this.compiler.GetTypeWriter(type, out enumerable);
			typeIndex = this.typeWriters.Count;
			this.typeWriters.Add(typeWriter);
			this.typeTable.Add(type, typeIndex);
			foreach (Type type2 in enumerable)
			{
				if (!(type2 == typeof(object)))
				{
					int num;
					this.GetTypeWriter(type2, out num);
				}
			}
			return typeWriter;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00024A38 File Offset: 0x00023E38
		public void WriteSharedResource<T>(T value)
		{
			if (value == null)
			{
				base.Write7BitEncodedInt(0);
				return;
			}
			int value2;
			if (!this.sharedResourceNames.TryGetValue(value, out value2))
			{
				value2 = this.sharedResourceNames.Count + 1;
				this.sharedResourceNames.Add(value, value2);
				this.sharedResources.Enqueue(value);
			}
			base.Write7BitEncodedInt(value2);
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00024AA4 File Offset: 0x00023EA4
		private void WriteSharedResources()
		{
			while (this.sharedResources.Count > 0)
			{
				object value = this.sharedResources.Dequeue();
				this.WriteObject<object>(value);
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00024AD4 File Offset: 0x00023ED4
		public void WriteExternalReference<T>(ExternalReference<T> reference)
		{
			if (reference == null)
			{
				this.Write(string.Empty);
				return;
			}
			string text = reference.Filename;
			if (string.IsNullOrEmpty(text))
			{
				this.Write(string.Empty);
				return;
			}
			if (!text.EndsWith(".xnb", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.WriteExternalReferenceNotXnb, new object[]
				{
					text,
					".xnb"
				}));
			}
			text = text.Substring(0, text.Length - ".xnb".Length);
			if (!text.StartsWith(this.rootDirectory, StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.WriteExternalReferenceBadPath, new object[]
				{
					text,
					this.rootDirectory
				}));
			}
			text = PathUtils.GetRelativePath(PathUtils.GetAbsoluteUri(this.referenceRelocationPath), text);
			this.Write(text);
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00024BB0 File Offset: 0x00023FB0
		private void WriteHeader()
		{
			this.OutStream = this.headerData;
			base.Write7BitEncodedInt(this.typeWriters.Count);
			foreach (ContentTypeWriter contentTypeWriter in this.typeWriters)
			{
				this.Write(contentTypeWriter.GetRuntimeReader(this.targetPlatform));
				this.Write(contentTypeWriter.TypeVersion);
			}
			base.Write7BitEncodedInt(this.sharedResourceNames.Count);
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00024C54 File Offset: 0x00024054
		private void WriteFinalOutput()
		{
			this.OutStream = this.finalOutput;
			this.Write(88);
			this.Write(78);
			this.Write(66);
			if (this.targetPlatform == TargetPlatform.Windows)
			{
				this.Write(119);
			}
			else if (this.targetPlatform == TargetPlatform.Xbox360)
			{
				this.Write(120);
			}
			else
			{
				if (this.targetPlatform != TargetPlatform.WindowsPhone)
				{
					throw new NotSupportedException();
				}
				this.Write(109);
			}
			if (this.compressContent)
			{
				this.WriteCompressedOutput();
				return;
			}
			this.WriteUncompressedOutput();
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00024CD8 File Offset: 0x000240D8
		private void WriteUncompressedOutput()
		{
			this.WriteVersionNumber(5);
			int num = (int)this.headerData.Length;
			int num2 = (int)this.contentData.Length;
			this.Write(10 + num + num2);
			this.OutStream.Write(this.headerData.GetBuffer(), 0, num);
			this.OutStream.Write(this.contentData.GetBuffer(), 0, num2);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00024D44 File Offset: 0x00024144
		private void WriteCompressedOutput()
		{
			this.WriteVersionNumber(32773);
			this.Write(0);
			int num = (int)this.headerData.Length;
			int num2 = (int)this.contentData.Length;
			this.Write(num + num2);
			using (Compressor compressor = new Compressor(this.OutStream))
			{
				compressor.Compress(this.headerData.GetBuffer(), num);
				compressor.Compress(this.contentData.GetBuffer(), num2);
				compressor.FlushOutput();
			}
			int num3 = (int)this.OutStream.Length;
			int num4 = 10 + num + num2;
			if (num3 < num4)
			{
				this.OutStream.Position = 6L;
				this.Write(num3);
				return;
			}
			this.OutStream.SetLength(4L);
			this.OutStream.Position = 4L;
			this.WriteUncompressedOutput();
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00024E34 File Offset: 0x00024234
		private void WriteVersionNumber(ushort version)
		{
			version |= (ushort)((int)this.targetProfile << 8 & (GraphicsProfile)32512);
			this.Write(version);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00024E5C File Offset: 0x0002425C
		public void Write(Vector2 value)
		{
			this.Write(value.X);
			this.Write(value.Y);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00024E84 File Offset: 0x00024284
		public void Write(Vector3 value)
		{
			this.Write(value.X);
			this.Write(value.Y);
			this.Write(value.Z);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00024EB8 File Offset: 0x000242B8
		public void Write(Vector4 value)
		{
			this.Write(value.X);
			this.Write(value.Y);
			this.Write(value.Z);
			this.Write(value.W);
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00024EFC File Offset: 0x000242FC
		public void Write(Matrix value)
		{
			this.Write(value.M11);
			this.Write(value.M12);
			this.Write(value.M13);
			this.Write(value.M14);
			this.Write(value.M21);
			this.Write(value.M22);
			this.Write(value.M23);
			this.Write(value.M24);
			this.Write(value.M31);
			this.Write(value.M32);
			this.Write(value.M33);
			this.Write(value.M34);
			this.Write(value.M41);
			this.Write(value.M42);
			this.Write(value.M43);
			this.Write(value.M44);
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00024FDC File Offset: 0x000243DC
		public void Write(Quaternion value)
		{
			this.Write(value.X);
			this.Write(value.Y);
			this.Write(value.Z);
			this.Write(value.W);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00025020 File Offset: 0x00024420
		public void Write(Color value)
		{
			this.Write(value.PackedValue);
		}

		// Token: 0x04000365 RID: 869
		private const ushort XnbVersion = 5;

		// Token: 0x04000366 RID: 870
		private const ushort XnbCompressedVersion = 32773;

		// Token: 0x04000367 RID: 871
		private const ushort XnbVersionProfileMask = 32512;

		// Token: 0x04000368 RID: 872
		private const int XnbVersionProfileShift = 8;

		// Token: 0x04000369 RID: 873
		private const int XnbVersionOffset = 4;

		// Token: 0x0400036A RID: 874
		private const int XnbFileSizeOffset = 6;

		// Token: 0x0400036B RID: 875
		private const int XnbPrologueSize = 10;

		// Token: 0x0400036C RID: 876
		private ContentCompiler compiler;

		// Token: 0x0400036D RID: 877
		private TargetPlatform targetPlatform;

		// Token: 0x0400036E RID: 878
		private GraphicsProfile targetProfile;

		// Token: 0x0400036F RID: 879
		private bool compressContent;

		// Token: 0x04000370 RID: 880
		private string rootDirectory;

		// Token: 0x04000371 RID: 881
		private string referenceRelocationPath;

		// Token: 0x04000372 RID: 882
		private Stream finalOutput;

		// Token: 0x04000373 RID: 883
		private MemoryStream headerData;

		// Token: 0x04000374 RID: 884
		private MemoryStream contentData;

		// Token: 0x04000375 RID: 885
		private Dictionary<Type, int> typeTable = new Dictionary<Type, int>();

		// Token: 0x04000376 RID: 886
		private List<ContentTypeWriter> typeWriters = new List<ContentTypeWriter>();

		// Token: 0x04000377 RID: 887
		private Dictionary<object, bool> recurseDetector = new Dictionary<object, bool>(new ReferenceEqualityComparer<object>());

		// Token: 0x04000378 RID: 888
		private Dictionary<object, int> sharedResourceNames = new Dictionary<object, int>(new ReferenceEqualityComparer<object>());

		// Token: 0x04000379 RID: 889
		private Queue<object> sharedResources = new Queue<object>();
	}
}
