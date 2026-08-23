using System.Security.Cryptography;

namespace Yaba.Domain.Primitives;

/// <summary>
/// Deterministic structured ids for Yaba (prefix-based, e.g. MB/2026-08).
/// Random hex via RandomNumberGenerator. Behavior preserved from legacy.
/// </summary>
public sealed class YabaGuidCreator : IYabaGuidCreator
{
    private static readonly char[] s_hexChars = "0123456789ABCDEF".ToCharArray();
    private const string MatchedTransactionPrefix = "MatchedTransaction/";

    public string CreateUniqueId() => Guid.NewGuid().ToString("N").ToUpperInvariant();

    private static string CreateRandomHexString(int numDigits)
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(numDigits);
        char[] chars = new char[numDigits];
        for (int i = 0; i < numDigits; i++)
        {
            chars[i] = s_hexChars[bytes[i] % 16];
        }
        return new string(chars);
    }

    public string CreateAllAccountsId() => "Account/__ALL__";

    public string CreateBuiltInMasterCategoryId(string builtInType) =>
        builtInType switch
        {
            "HiddenMastercategory" => "MasterCategory/__Hidden__",
            "IncomeMasterCategory" => "MasterCategory/__Income__",
            "InternalMasterCategory" => "MasterCategory/__Internal__",
            "UncategorizedMasterCategory" => "MasterCategory/__Uncategorized__",
            "PreYabaDebtMasterCategory" => "MasterCategory/__PreYabaDebtMaster__",
            _ => throw new ArgumentException(
                $"Unrecognized built-in master category: {builtInType}",
                nameof(builtInType)
            ),
        };

    public string CreateSubCategoryIdForPreYabaDebtAccount(string accountId) =>
        $"Category/PreYabaDebt/{accountId}";

    public string CreateBuiltInSubCategoryId(string builtInType) =>
        builtInType switch
        {
            "DeferredIncomeSubCategory" => "Category/__DeferredIncome__",
            "ImmediateIncomeSubCategory" => "Category/__ImmediateIncome__",
            "SplitSubCategory" => "Category/__Split__",
            "UncategorizedSubCategory" => "Category/__UncategorizedSub__",
            _ => throw new ArgumentException(
                $"Unrecognized built-in category: {builtInType}",
                nameof(builtInType)
            ),
        };

    public string CreateMonthlyBudgetId(DateWithoutTime date) => $"MB/{date.ToMonthOnlyString()}";

    public string CreateMonthlyMasterCategoryBudgetId(
        DateWithoutTime date,
        string masterCategoryId
    ) => $"MMCB/{date.ToMonthOnlyString()}/{masterCategoryId}";

    public string CreateMonthlySubCategoryBudgetId(DateWithoutTime date, string subCategoryId) =>
        $"MCB/{date.ToMonthOnlyString()}/{subCategoryId}";

    public string CreateTransferPayeeId(string accountId) => $"Payee/Transfer:{accountId}";

    public string CreateShortUid(string prefix, int numDigits = 8) =>
        prefix + CreateRandomHexString(numDigits);

    public string CreateMatchedTransactionId(
        string parentTransactionId,
        string transactionIdBeingCloned
    ) => $"MT/{parentTransactionId}/{MatchedTransactionPrefix}{transactionIdBeingCloned}";

    public string GetOriginalTransactionIdFromMatchedTransactionId(string matchedTransactionId)
    {
        int idx = matchedTransactionId.LastIndexOf(
            MatchedTransactionPrefix,
            StringComparison.Ordinal
        );
        if (idx < 0)
        {
            throw new InvalidOperationException(
                $"Could not find MatchedTransaction prefix in {matchedTransactionId}."
            );
        }

        string ret = matchedTransactionId[(idx + MatchedTransactionPrefix.Length)..];
        if (string.IsNullOrEmpty(ret))
        {
            throw new InvalidOperationException(
                $"Could not find MatchedTransaction prefix in {matchedTransactionId}."
            );
        }
        return ret;
    }

    public string CreateTransactionIdForImportedTransaction(string importedId) =>
        $"Transaction/{importedId}";

    /// <summary>Finds next free id by suffixing _N, matching AS3's
    /// context-aware creation for scheduled/transfer transactions.</summary>
    public string CreateTransactionIdForEnteredScheduledTransaction(
        string scheduledTransactionId,
        DateWithoutTime date,
        Func<string, bool> exists
    )
    {
        string dateStr = date.ToStandardSerializationFormatString();
        int count = 0;
        string ret;
        do
        {
            ret = $"{scheduledTransactionId}_{dateStr}_{count++}";
        } while (exists(ret));
        return ret;
    }

    public string CreateTransactionIdForTransferTransaction(
        string sourceTransactionId,
        Func<string, bool> exists
    )
    {
        int count = 0;
        string ret;
        do
        {
            ret = $"{sourceTransactionId}_T_{count++}";
        } while (exists(ret));
        return ret;
    }
}
