using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;

namespace Terraria.Testing
{
	// Token: 0x020002CA RID: 714
	public static class LockstepDebug
	{
		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06002410 RID: 9232 RVA: 0x0054EADE File Offset: 0x0054CCDE
		// (set) Token: 0x06002411 RID: 9233 RVA: 0x0054EAE5 File Offset: 0x0054CCE5
		public static bool Enabled { get; private set; }

		// Token: 0x06002412 RID: 9234 RVA: 0x0054EAF0 File Offset: 0x0054CCF0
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

		// Token: 0x06002413 RID: 9235 RVA: 0x0054EBAC File Offset: 0x0054CDAC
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

		// Token: 0x06002414 RID: 9236 RVA: 0x0054EC7C File Offset: 0x0054CE7C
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

		// Token: 0x06002415 RID: 9237 RVA: 0x0054ED57 File Offset: 0x0054CF57
		public static void Step(params object[] args)
		{
			LockstepDebug.Step(string.Join(", ", args));
		}

		// Token: 0x06002416 RID: 9238 RVA: 0x0054ED6C File Offset: 0x0054CF6C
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

		// Token: 0x06002417 RID: 9239 RVA: 0x0054EE7F File Offset: 0x0054D07F
		private static void WriteStep(string state)
		{
			LockstepDebug._writer.Write(state);
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x0054EE8C File Offset: 0x0054D08C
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

		// Token: 0x06002419 RID: 9241 RVA: 0x0054EEC9 File Offset: 0x0054D0C9
		private static void WriteControlMessage(string s)
		{
			LockstepDebug._writer.Write(LockstepDebug._controlCode + s);
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x0054EEE0 File Offset: 0x0054D0E0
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

		// Token: 0x04001DDB RID: 7643
		private static long stepCount;

		// Token: 0x04001DDC RID: 7644
		private static long lastSuccessfulStep;

		// Token: 0x04001DDD RID: 7645
		private static bool stopAtLastStep;

		// Token: 0x04001DDE RID: 7646
		private static LockstepDebug.ExpensiveStepRateState expensiveStepState;

		// Token: 0x04001DDF RID: 7647
		private static bool _init;

		// Token: 0x04001DE0 RID: 7648
		private static bool isHost;

		// Token: 0x04001DE1 RID: 7649
		private static string Identifier = "Terraria.LockstepDebug";

		// Token: 0x04001DE2 RID: 7650
		private static int BufSize = 65535;

		// Token: 0x04001DE3 RID: 7651
		private static BinaryReader _reader;

		// Token: 0x04001DE4 RID: 7652
		private static BinaryWriter _writer;

		// Token: 0x04001DE5 RID: 7653
		private static readonly object _lock = new object();

		// Token: 0x04001DE6 RID: 7654
		private static string _controlCode = "ģ4䕧";

		// Token: 0x020002CB RID: 715
		private struct ExpensiveStepRateState
		{
			// Token: 0x0600241C RID: 9244 RVA: 0x0054EF6C File Offset: 0x0054D16C
			public ExpensiveStepRateState(bool increaseThreshold)
			{
				this.stepRate = 1L;
				this.remainingSkips = 0L;
				this.stepRateIncreaseCount = 0;
				this.stepRateIncreaseThreshold = TimeSpan.FromSeconds((double)(increaseThreshold ? 30 : 20));
				this.stepTime = new Stopwatch();
				this.timedStepCount = 0L;
			}

			// Token: 0x0600241D RID: 9245 RVA: 0x0054EFB8 File Offset: 0x0054D1B8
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

			// Token: 0x04001DE7 RID: 7655
			public long stepRate;

			// Token: 0x04001DE8 RID: 7656
			public long remainingSkips;

			// Token: 0x04001DE9 RID: 7657
			public int stepRateIncreaseCount;

			// Token: 0x04001DEA RID: 7658
			public TimeSpan stepRateIncreaseThreshold;

			// Token: 0x04001DEB RID: 7659
			public Stopwatch stepTime;

			// Token: 0x04001DEC RID: 7660
			public long timedStepCount;
		}
	}
}
