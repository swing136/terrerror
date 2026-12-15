using System;
using System.ComponentModel;
using System.IO;
using Microsoft.Xna.Framework.Media;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000106 RID: 262
	[LocalizedContentProcessor("VideoProcessorDisplayName")]
	public class VideoProcessor : ContentProcessor<VideoContent, VideoContent>
	{
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x00021C70 File Offset: 0x00021070
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x00021C84 File Offset: 0x00021084
		[LocalizedDisplayName("VideoProcessorParameterSoundTrackType")]
		[DefaultValue(VideoSoundtrackType.Music)]
		[LocalizedDescription("VideoProcessorParameterSoundTrackTypeDescription")]
		public VideoSoundtrackType VideoSoundtrackType
		{
			get
			{
				return this.soundtrackType;
			}
			set
			{
				this.soundtrackType = value;
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00021C98 File Offset: 0x00021098
		public override VideoContent Process(VideoContent input, ContentProcessorContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			string text = Path.ChangeExtension(context.OutputFilename, "wmv");
			string directoryName = Path.GetDirectoryName(text);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			try
			{
				File.Copy(input.Filename, text, true);
				File.SetAttributes(text, FileAttributes.Normal);
			}
			catch
			{
				PathUtils.SafeDeleteFile(text);
				throw;
			}
			context.AddOutputFile(text);
			return new VideoContent(text)
			{
				VideoSoundtrackType = this.soundtrackType
			};
		}

		// Token: 0x04000321 RID: 801
		private VideoSoundtrackType soundtrackType;
	}
}
