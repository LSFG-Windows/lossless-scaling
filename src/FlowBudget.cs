namespace LosslessPacer;

public sealed record PacingPlan(double BaseFps, double TargetHz, double Multiplier, int FlowScalePct);

public static class FlowBudget
{
    public static int RecommendedFlowScale(int heightPx) =>
        heightPx >= 2160 ? 50 : (heightPx >= 1440 ? 75 : 100);

    public static PacingPlan Compute(double baseFps, double targetHz, int heightPx) =>
        new(baseFps, targetHz, Math.Round(targetHz / baseFps, 2), RecommendedFlowScale(heightPx));
}
