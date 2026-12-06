using HYDRON.Models;

namespace HYDRON.Core
{
    public static class SystemConstants
    {
        public static readonly Atomos TxReward =
            Atomos.FromDenomination(1, Denominations.Hya);

        public static readonly Atomos TransactionBlockCoreReward =
            Atomos.FromDenomination(1, Denominations.Hyb);

        public static readonly Atomos TransactionBlockEdgeRewardPool =
            Atomos.FromDenomination(1, Denominations.Hyb);

        public static readonly Atomos StateBlockCoreReward =
            Atomos.FromDenomination(1, Denominations.Hyg);

        public static readonly Atomos StateBlockEdgeRewardPool =
            Atomos.FromDenomination(1, Denominations.Hyg);

        public static readonly Atomos MinimumFee =
            Atomos.FromDenomination(1, Denominations.Hyd);

        public const int FirstValidatorFeeSharePercent = 50;

        public const int MaxActiveFeelessTransactionsPerAccount = 1;

        public const int TransactionsPerBlock = 100;

        public const int BlocksPerStateBlock = 100;

        public const int ImmutabilityDepth = 100;

        public const double SupermajorityThreshold = 2.0 / 3.0;

        public const decimal HydrogenIonizationEnergyEv = 13.6m;

        public static bool IsSupermajority(int approvals, int total) =>
            total > 0 && approvals >= Math.Ceiling(total * SupermajorityThreshold);

        public static bool IsValidFee(Atomos fee) =>
            fee == Atomos.Zero || fee >= MinimumFee;

        public static bool RequiresFee(int activeFeelessTransactions) =>
            activeFeelessTransactions >= MaxActiveFeelessTransactionsPerAccount;
    }
}