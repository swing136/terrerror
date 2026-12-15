using System;
using System.IO;
using System.Reflection;
using Microsoft.Xna.Framework.Media;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000154 RID: 340
	[ContentTypeWriter]
	internal class VideoWriter : BuiltinTypeWriter<VideoContent>
	{
		// Token: 0x060007C9 RID: 1993 RVA: 0x00026FD8 File Offset: 0x000263D8
		protected internal override void Write(ContentWriter output, VideoContent value)
		{
			if (output == null)
			{
				throw new ArgumentNullException("ouput");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			output.WriteObject<string>(Path.GetFileName(value.Filename));
			output.WriteObject<int>((int)value.Duration.TotalMilliseconds);
			output.WriteObject<int>(value.Width);
			output.WriteObject<int>(value.Height);
			output.WriteObject<float>(value.FramesPerSecond);
			int videoSoundtrackType = (int)value.VideoSoundtrackType;
			output.WriteObject<int>(videoSoundtrackType);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0002705C File Offset: 0x0002645C
		public override string GetRuntimeType(TargetPlatform targetPlatform)
		{
			return ContentTypeWriter.GetStrongTypeName(typeof(Video), targetPlatform);
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x0002707C File Offset: 0x0002647C
		protected override Assembly RuntimeAssembly
		{
			get
			{
				return typeof(Video).Assembly;
			}
		}
	}
}
