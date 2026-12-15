using System;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020000F4 RID: 244
	public abstract class ContentProcessor<TInput, TOutput> : IContentProcessor
	{
		// Token: 0x060005AB RID: 1451
		public abstract TOutput Process(TInput input, ContentProcessorContext context);

		// Token: 0x060005AC RID: 1452 RVA: 0x0001D6EC File Offset: 0x0001CAEC
		object IContentProcessor.Process(object input, ContentProcessorContext context)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (!(input is TInput))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.WrongContentProcessorInputType, new object[]
				{
					base.GetType().Name,
					typeof(TInput),
					input.GetType()
				}));
			}
			TInput input2 = (TInput)((object)input);
			return this.Process(input2, context);
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001D764 File Offset: 0x0001CB64
		Type IContentProcessor.InputType
		{
			get
			{
				return typeof(TInput);
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x0001D77C File Offset: 0x0001CB7C
		Type IContentProcessor.OutputType
		{
			get
			{
				return typeof(TOutput);
			}
		}
	}
}
