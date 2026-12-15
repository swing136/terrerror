using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;

namespace Terraria.Testing
{
	// Token: 0x02000268 RID: 616
	public static class LockstepDebug
	{
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06001F89 RID: 8073 RVA: 0x005250DB File Offset: 0x005232DB
		// (set) Token: 0x06001F8A RID: 8074 RVA: 0x005250E2 File Offset: 0x005232E2
		public static bool Enabled { get; private set; }

		// Token: 0x06001F8B RID: 8075 RVA: 0x005250EC File Offset: 0x005232EC
		private static void Init()
		{
			if (LockstepDebug._init)
			{
				return;
			}
			PipeStream pipeStream;
			try
			{
				NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream(LockstepDebug.Identifier);
				namedPipeClientStream.Connect(1);
				pipeStream = namedPipeClientStream;
				Trace.WriteLine("LockstepDebug connected to server.");
			}
			catch (TimeoutException)
			{
				Trace.WriteLine("LockstepDebug waiting for connection from client.");
				LockstepDebug.isHost = true;
				NamedPipeServerStream namedPipeServerStream = new NamedPipeServerStream(LockstepDebug.Identifier, PipeDirection.InOut, 1, PipeTransmissionMode.Message, PipeOptions.WriteThrough, LockstepDebug.BufSize, LockstepDebug.BufSize);
				namedPipeServerStream.WaitForConnection();
				pipeStream = namedPipeServerStream;
			}
			LockstepDebug._reader = new BinaryReader(pipeStream);
			LockstepDebug._writer = new BinaryWriter(pipeStream);
			LockstepDebug.WriteStep("Init");
			if (LockstepDebug.ReadStep() != "Init")
			{
				throw new Exception("Shared memory communication failed");
			}
			LockstepDebug._init = true;
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x005251A8 File Offset: 0x005233A8
		public static void Enable()
		{
			LockstepDebug.Init();
			LockstepDebug.Enabled = true;
			bool increaseThreshold = false;
			if (LockstepDebug.lastSuccessfulStep == 0L)
			{
				Trace.WriteLine("LockstepDebug enabled.");
			}
			else if (LockstepDebug.stepCount == LockstepDebug.lastSuccessfulStep + 1L)
			{
				LockstepDebug.stopAtLastStep = true;
				Trace.WriteLine("LockstepDebug rerun detected. Skipping to and stopping at step " + LockstepDebug.lastSuccessfulStep);
			}
			else
			{
				Trace.WriteLine(string.Format("LockstepDebug rerun detected. Skipping to step {0}. Up to {1} steps to find mismatch.", LockstepDebug.lastSuccessfulStep, LockstepDebug.stepCount - LockstepDebug.lastSuccessfulStep));
				if (LockstepDebug.expensiveStepState.stepRateIncreaseCount == 1)
				{
					increaseThreshold = true;
				}
			}
			LockstepDebug.WriteStep("Enable");
			if (LockstepDebug.ReadStep() != "Enable")
			{
				throw new Exception("Enable sync failed");
			}
			LockstepDebug.stepCount = 0L;
			LockstepDebug.expensiveStepState = new LockstepDebug.ExpensiveStepRateState(increaseThreshold);
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x00525278 File Offset: 0x00523478
		public static void ExpensiveStep<T>(Func<T> expensiveArg, params object[] args)
		{
			if (!LockstepDebug.Enabled)
			{
				return;
			}
			if (LockstepDebug.stepCount + 1L < LockstepDebug.lastSuccessfulStep)
			{
				LockstepDebug.stepCount += 1L;
				return;
			}
			if (LockstepDebug.expensiveStepState.remainingSkips > 0L)
			{
				LockstepDebug.stepCount += 1L;
				LockstepDebug.expensiveStepState.remainingSkips = LockstepDebug.expensiveStepState.remainingSkips - 1L;
				return;
			}
			if (LockstepDebug.isHost)
			{
				LockstepDebug.expensiveStepState.CheckAndIncreaseStepRate();
			}
			LockstepDebug.expensiveStepState.stepTime.Start();
			LockstepDebug.Step(new object[]
			{
				expensiveArg(),
				string.Join(", ", args)
			});
			LockstepDebug.expensiveStepState.stepTime.Stop();
			LockstepDebug.expensiveStepState.timedStepCount = LockstepDebug.expensiveStepState.timedStepCount + 1L;
			LockstepDebug.expensiveStepState.remainingSkips = LockstepDebug.expensiveStepState.stepRate - 1L;
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x00525353 File Offset: 0x00523553
		public static void Step(params object[] args)
		{
			LockstepDebug.Step(string.Join(", ", args));
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x00525368 File Offset: 0x00523568
		public static void Step(string state)
		{
			if (!LockstepDebug.Enabled)
			{
				return;
			}
			if (state.Length > LockstepDebug.BufSize / 2)
			{
				throw new ArgumentException("String too large");
			}
			LockstepDebug.stepCount += 1L;
			if (LockstepDebug.stepCount < LockstepDebug.lastSuccessfulStep)
			{
				return;
			}
			LockstepDebug.WriteStep(state);
			string text = LockstepDebug.ReadStep();
			if (!(text != state))
			{
				if (LockstepDebug.stepCount == LockstepDebug.lastSuccessfulStep && LockstepDebug.stopAtLastStep)
				{
					Trace.WriteLine("LockstepDebug reached the last match from the previous run. Debug from here to identify desync");
					if (Debugger.IsAttached)
					{
						Debugger.Break();
					}
					else
					{
						Debugger.Launch();
					}
				}
				LockstepDebug.lastSuccessfulStep = LockstepDebug.stepCount;
				return;
			}
			LockstepDebug.Enabled = false;
			Trace.WriteLine(string.Format("Lockstep mismatch. Step: {0}\nSent: {1}\nRecv: {2}", LockstepDebug.stepCount, state, text));
			if (LockstepDebug.lastSuccessfulStep < LockstepDebug.stepCount - 1L)
			{
				Trace.WriteLine(string.Format("Expensive steps were skipped. Rerun to narrow down the mismatch. Last successful step was {0} steps ago", LockstepDebug.stepCount - LockstepDebug.lastSuccessfulStep));
				return;
			}
			if (LockstepDebug.lastSuccessfulStep == LockstepDebug.stepCount)
			{
				Trace.WriteLine("Last successful step mismatch. The rerun was not deterministic.");
			}
			if (Debugger.IsAttached)
			{
				Debugger.Break();
				return;
			}
			Debugger.Launch();
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x0052547B File Offset: 0x0052367B
		private static void WriteStep(string state)
		{
			LockstepDebug._writer.Write(state);
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x00525488 File Offset: 0x00523688
		private static string ReadStep()
		{
			string text;
			for (;;)
			{
				text = LockstepDebug._reader.ReadString();
				if (!text.StartsWith(LockstepDebug._controlCode))
				{
					break;
				}
				LockstepDebug.HandleControlMessage(text.Substring(LockstepDebug._controlCode.Length));
			}
			return text;
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x005254C5 File Offset: 0x005236C5
		private static void WriteControlMessage(string s)
		{
			LockstepDebug._writer.Write(LockstepDebug._controlCode + s);
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x005254DC File Offset: 0x005236DC
		private static void HandleControlMessage(string v)
		{
			if (v.StartsWith("StepRate: "))
			{
				int num = int.Parse(v.Substring("StepRate: ".Length));
				Trace.WriteLine("LockstepDebug control message received. Reducing step rate to 1 in " + num);
				LockstepDebug.expensiveStepState.stepRateIncreaseCount = LockstepDebug.expensiveStepState.stepRateIncreaseCount + 1;
				LockstepDebug.expensiveStepState.stepRate = (long)num;
			}
		}

		// Token: 0x04001ADC RID: 6876
		private static long stepCount;

		// Token: 0x04001ADD RID: 6877
		private static long lastSuccessfulStep;

		// Token: 0x04001ADE RID: 6878
		private static bool stopAtLastStep;

		// Token: 0x04001ADF RID: 6879
		private static LockstepDebug.ExpensiveStepRateState expensiveStepState;

		// Token: 0x04001AE0 RID: 6880
		private static bool _init;

		// Token: 0x04001AE1 RID: 6881
		private static bool isHost;

		// Token: 0x04001AE2 RID: 6882
		private static string Identifier = "Terraria.LockstepDebug";

		// Token: 0x04001AE3 RID: 6883
		private static int BufSize = 65535;

		// Token: 0x04001AE4 RID: 6884
		private static BinaryReader _reader;

		// Token: 0x04001AE5 RID: 6885
		private static BinaryWriter _writer;

		// Token: 0x04001AE6 RID: 6886
		private static readonly object _lock = new object();

		// Token: 0x04001AE7 RID: 6887
		private static string _controlCode = "ģ4䕧";

		// Token: 0x02000269 RID: 617
		private struct ExpensiveStepRateState
		{
			// Token: 0x06001F95 RID: 8085 RVA: 0x00525568 File Offset: 0x00523768
			public ExpensiveStepRateState(bool increaseThreshold)
			{
				this.stepRate = 1L;
				this.remainingSkips = 0L;
				this.stepRateIncreaseCount = 0;
				this.stepRateIncreaseThreshold = TimeSpan.FromSeconds((double)(increaseThreshold ? 30 : 20));
				this.stepTime = new Stopwatch();
				this.timedStepCount = 0L;
			}

			// Token: 0x06001F96 RID: 8086 RVA: 0x005255B4 File Offset: 0x005237B4
			internal void CheckAndIncreaseStepRate()
			{
				if (this.stepTime.Elapsed < this.stepRateIncreaseThreshold || this.timedStepCount <= 1L)
				{
					return;
				}
				this.stepRateIncreaseCount++;
				this.stepRate *= this.timedStepCount;
				this.timedStepCount = 0L;
				this.stepTime.Restart();
				Trace.WriteLine("LockstepDebug is taking too long. Reducing step rate to 1 in " + this.stepRate);
				LockstepDebug.WriteControlMessage("StepRate: " + this.stepRate);
			}

			// Token: 0x04001AE8 RID: 6888
			public long stepRate;

			// Token: 0x04001AE9 RID: 6889
			public long remainingSkips;

			// Token: 0x04001AEA RID: 6890
			public int stepRateIncreaseCount;

			// Token: 0x04001AEB RID: 6891
			public TimeSpan stepRateIncreaseThreshold;

			// Token: 0x04001AEC RID: 6892
			public Stopwatch stepTime;

			// Token: 0x04001AED RID: 6893
			public long timedStepCount;
		}
	}
}
