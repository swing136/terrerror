using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000B3 RID: 179
	public sealed class AnimationKeyframe : IComparable<AnimationKeyframe>
	{
		// Token: 0x060003C5 RID: 965 RVA: 0x00016038 File Offset: 0x00015438
		private AnimationKeyframe()
		{
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0001604C File Offset: 0x0001544C
		public AnimationKeyframe(TimeSpan time, Matrix transform)
		{
			this.time = time;
			this.transform = transform;
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00016070 File Offset: 0x00015470
		[ContentSerializerIgnore]
		public TimeSpan Time
		{
			get
			{
				return this.time;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00016084 File Offset: 0x00015484
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x00016098 File Offset: 0x00015498
		[ContentSerializerIgnore]
		public Matrix Transform
		{
			get
			{
				return this.transform;
			}
			set
			{
				this.transform = value;
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000160AC File Offset: 0x000154AC
		public int CompareTo(AnimationKeyframe other)
		{
			return this.time.CompareTo(other.time);
		}

		// Token: 0x04000244 RID: 580
		[ContentSerializer(ElementName = "Time")]
		private TimeSpan time;

		// Token: 0x04000245 RID: 581
		[ContentSerializer(ElementName = "Transform")]
		private Matrix transform;
	}
}
