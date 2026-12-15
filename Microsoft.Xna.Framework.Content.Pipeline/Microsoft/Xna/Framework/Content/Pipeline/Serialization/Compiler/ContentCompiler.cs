using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x0200011C RID: 284
	public sealed class ContentCompiler
	{
		// Token: 0x060006FE RID: 1790 RVA: 0x000242F0 File Offset: 0x000236F0
		internal ContentCompiler()
		{
			foreach (ContentTypeWriter writer in this.typeWriterFactory.Initialize())
			{
				this.AddTypeWriter(writer);
			}
			List<ContentTypeWriter> list = new List<ContentTypeWriter>(this.writerInstances.Values);
			foreach (ContentTypeWriter writer2 in list)
			{
				this.InitializeTypeWriter(writer2);
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x000243E4 File Offset: 0x000237E4
		internal void Compile(Stream output, object value, TargetPlatform targetPlatform, GraphicsProfile targetProfile, bool compressContent, string rootDirectory, string referenceRelocationPath)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!Enum.IsDefined(typeof(TargetPlatform), targetPlatform))
			{
				throw new ArgumentOutOfRangeException("targetPlatform");
			}
			if (!Enum.IsDefined(typeof(GraphicsProfile), targetProfile))
			{
				throw new ArgumentOutOfRangeException("targetProfile");
			}
			if (string.IsNullOrEmpty(rootDirectory))
			{
				throw new ArgumentNullException("rootDirectory");
			}
			if (string.IsNullOrEmpty(referenceRelocationPath))
			{
				throw new ArgumentNullException("referenceRelocationPath");
			}
			if (compressContent)
			{
				compressContent = this.ShouldCompressContent(targetPlatform, value);
			}
			using (ContentWriter contentWriter = new ContentWriter(this, output, targetPlatform, targetProfile, compressContent, rootDirectory, referenceRelocationPath))
			{
				contentWriter.WriteObject<object>(value);
				contentWriter.FlushOutput();
			}
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000244D0 File Offset: 0x000238D0
		private bool ShouldCompressContent(TargetPlatform targetPlatform, object value)
		{
			if (targetPlatform == TargetPlatform.WindowsPhone)
			{
				return false;
			}
			ContentTypeWriter typeWriterInternal = this.GetTypeWriterInternal(value.GetType());
			return typeWriterInternal.ShouldCompressContent(targetPlatform, value);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000244F8 File Offset: 0x000238F8
		public ContentTypeWriter GetTypeWriter(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			ContentTypeWriter typeWriterInternal = this.GetTypeWriterInternal(type);
			this.RecordDependency(typeWriterInternal.TargetType);
			return typeWriterInternal;
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00024530 File Offset: 0x00023930
		internal ContentTypeWriter GetTypeWriter(Type type, out IEnumerable<Type> dependencies)
		{
			ContentTypeWriter typeWriterInternal = this.GetTypeWriterInternal(type);
			dependencies = this.writerDependencies[typeWriterInternal];
			return typeWriterInternal;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00024554 File Offset: 0x00023954
		private ContentTypeWriter GetTypeWriterInternal(Type type)
		{
			ContentTypeWriter contentTypeWriter;
			if (!this.writerInstances.TryGetValue(type, out contentTypeWriter))
			{
				contentTypeWriter = this.typeWriterFactory.CreateWriter(type);
				this.AddTypeWriter(contentTypeWriter);
				this.InitializeTypeWriter(contentTypeWriter);
			}
			return contentTypeWriter;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00024590 File Offset: 0x00023990
		private void AddTypeWriter(ContentTypeWriter writer)
		{
			Type targetType = writer.TargetType;
			if (this.writerInstances.ContainsKey(targetType))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.DuplicateTypeHandler, new object[]
				{
					typeof(ContentTypeWriter).Name,
					writer.GetType().AssemblyQualifiedName,
					this.writerInstances[targetType].GetType().AssemblyQualifiedName,
					targetType
				}));
			}
			this.writerInstances.Add(targetType, writer);
			this.writerDependencies.Add(writer, new List<Type>());
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0002462C File Offset: 0x00023A2C
		private void InitializeTypeWriter(ContentTypeWriter writer)
		{
			this.initializeContext.Push(writer);
			try
			{
				writer.DoInitialize(this);
			}
			finally
			{
				this.initializeContext.Pop();
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00024678 File Offset: 0x00023A78
		private void RecordDependency(Type type)
		{
			ContentTypeWriter key = this.initializeContext.Peek();
			List<Type> list = this.writerDependencies[key];
			if (!list.Contains(type))
			{
				list.Add(type);
			}
		}

		// Token: 0x04000361 RID: 865
		private ContentTypeWriterFactory typeWriterFactory = new ContentTypeWriterFactory();

		// Token: 0x04000362 RID: 866
		private Dictionary<Type, ContentTypeWriter> writerInstances = new Dictionary<Type, ContentTypeWriter>();

		// Token: 0x04000363 RID: 867
		private Dictionary<ContentTypeWriter, List<Type>> writerDependencies = new Dictionary<ContentTypeWriter, List<Type>>();

		// Token: 0x04000364 RID: 868
		private Stack<ContentTypeWriter> initializeContext = new Stack<ContentTypeWriter>();
	}
}
