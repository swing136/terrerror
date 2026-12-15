using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using Microsoft.Xna.Framework.Content.Pipeline.Audio;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000105 RID: 261
	[LocalizedContentProcessor("SongProcessorDisplayName")]
	public class SongProcessor : ContentProcessor<AudioContent, SongContent>
	{
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x00021B64 File Offset: 0x00020F64
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x00021B78 File Offset: 0x00020F78
		[LocalizedDescription("AudioProcessorParameterQualityDescription")]
		[DefaultValue(ConversionQuality.Best)]
		[LocalizedDisplayName("AudioProcessorParameterQuality")]
		public ConversionQuality Quality
		{
			get
			{
				return this.quality;
			}
			set
			{
				this.quality = value;
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00021B8C File Offset: 0x00020F8C
		public override SongContent Process(AudioContent input, ContentProcessorContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (input.FileType != AudioFileType.Mp3 && input.FileType != AudioFileType.Wav && input.FileType != AudioFileType.Wma)
			{
				throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.SongProcessorUnsupportedFormat, new object[]
				{
					base.GetType(),
					input.FileName
				}));
			}
			string text = Path.ChangeExtension(context.OutputFilename, "wma");
			string directoryName = Path.GetDirectoryName(text);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			input.ConvertFormat(ConversionFormat.WindowsMedia, this.quality, text);
			context.AddOutputFile(text);
			return new SongContent(Path.GetFileName(text), (int)input.Duration.TotalMilliseconds);
		}

		// Token: 0x04000320 RID: 800
		private ConversionQuality quality = ConversionQuality.Best;
	}
}
