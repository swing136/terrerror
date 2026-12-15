using System;
using System.ComponentModel;
using Microsoft.Xna.Framework.Content.Pipeline.Audio;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000107 RID: 263
	[LocalizedContentProcessor("SoundEffectProcessorDisplayName")]
	public class SoundEffectProcessor : ContentProcessor<AudioContent, SoundEffectContent>
	{
		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x00021D5C File Offset: 0x0002115C
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x00021D70 File Offset: 0x00021170
		[DefaultValue(ConversionQuality.Best)]
		[LocalizedDisplayName("AudioProcessorParameterQuality")]
		[LocalizedDescription("AudioProcessorParameterQualityDescription")]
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

		// Token: 0x06000657 RID: 1623 RVA: 0x00021D84 File Offset: 0x00021184
		public override SoundEffectContent Process(AudioContent input, ContentProcessorContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			ConversionFormat formatType = ConversionFormat.Pcm;
			if (context.TargetPlatform == TargetPlatform.Windows || context.TargetPlatform == TargetPlatform.WindowsPhone)
			{
				formatType = ((this.Quality != ConversionQuality.Best) ? ConversionFormat.Adpcm : ConversionFormat.Pcm);
			}
			else if (context.TargetPlatform == TargetPlatform.Xbox360)
			{
				formatType = ConversionFormat.Xma;
			}
			input.ConvertFormat(formatType, this.quality, null);
			return new SoundEffectContent(input.Format.NativeWaveFormat, input.Data, input.LoopStart, input.LoopLength, (int)input.Duration.TotalMilliseconds);
		}

		// Token: 0x04000322 RID: 802
		private ConversionQuality quality = ConversionQuality.Best;
	}
}
