using System;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000002 RID: 2
	internal class VideoReader : ContentTypeReader<Video>
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002150 File Offset: 0x00000350
		protected internal override Video Read(ContentReader input, Video existingInstance)
		{
			string referenceName = input.ReadObject<string>();
			string absolutePathToReference = input.GetAbsolutePathToReference(referenceName);
			int duration = input.ReadObject<int>();
			int width = input.ReadObject<int>();
			int height = input.ReadObject<int>();
			float framesPerSecond = input.ReadObject<float>();
			VideoSoundtrackType soundtrackType = (VideoSoundtrackType)input.ReadObject<int>();
			return new Video(GraphicsContentHelper.GraphicsDeviceFromContentReader(input), absolutePathToReference, duration, width, height, framesPerSecond, soundtrackType);
		}
	}
}
