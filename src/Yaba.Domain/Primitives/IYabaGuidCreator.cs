namespace Yaba.Domain.Primitives;

/// <summary>
/// Deterministic id factory for Yaba entities. Prefix-based ids (e.g. "MB/2026-08") for .yaba
/// persistence.
/// </summary>
public interface IYabaGuidCreator
{
    string CreateUniqueId();

    string CreateAllAccountsId();
    string CreateBuiltInMasterCategoryId(string builtInType);
    string CreateSubCategoryIdForPreYabaDebtAccount(string accountId);
    string CreateBuiltInSubCategoryId(string builtInType);
    string CreateMonthlyBudgetId(DateWithoutTime date);
    string CreateMonthlyMasterCategoryBudgetId(DateWithoutTime date, string masterCategoryId);
    string CreateMonthlySubCategoryBudgetId(DateWithoutTime date, string subCategoryId);
    string CreateTransferPayeeId(string accountId);
    string CreateShortUid(string prefix, int numDigits = 8);
    string CreateMatchedTransactionId(string parentTransactionId, string transactionIdBeingCloned);
    string GetOriginalTransactionIdFromMatchedTransactionId(string matchedTransactionId);
    string CreateTransactionIdForImportedTransaction(string importedId);
}
