using LosslessPacer;

var plan = FlowBudget.Compute(60.0, 165.0, 1440);
Console.WriteLine($"lossless-scaling | base={plan.BaseFps:F1}fps | target={plan.TargetHz:F1}Hz | mult={plan.Multiplier:F2}x | flow_scale={plan.FlowScalePct}%");
