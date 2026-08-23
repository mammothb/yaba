using Yaba.Domain.Primitives;

namespace Yaba.Domain.Tests.Primitives;

[Trait("Category", "Primitives")]
public class YabaGuidCreatorTests
{
    private readonly YabaGuidCreator _sut = new();

    [Fact]
    public void CreateUniqueId_IsHexUpper()
    {
        string id = _sut.CreateUniqueId();
        Assert.Equal(32, id.Length);
        Assert.All(id, c => Assert.Contains(c, "0123456789ABCDEF"));
    }

    [Fact]
    public void CreateUniqueId_Unique()
    {
        string a = _sut.CreateUniqueId();
        string b = _sut.CreateUniqueId();
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void DeterministicIds_SameInputSameOutput()
    {
        for (int i = 0; i < 1000; i++)
        {
            var date = new DateWithoutTime(2026, 7, 23);
            string a = _sut.CreateMonthlyBudgetId(date);
            string b = _sut.CreateMonthlyBudgetId(date);
            Assert.Equal(a, b);
        }
    }

    [Theory]
    [InlineData(2026, 7, "MB/2026-08")]
    [InlineData(2026, 0, "MB/2026-01")]
    [InlineData(2024, 11, "MB/2024-12")]
    public void CreateMonthlyBudgetId_Format(int year, int month, string expected)
    {
        var d = new DateWithoutTime(year, month, 1);
        Assert.Equal(expected, _sut.CreateMonthlyBudgetId(d));
    }

    [Fact]
    public void CreateMonthlySubCategoryBudgetId_Format()
    {
        var d = new DateWithoutTime(2026, 7, 1);
        string id = _sut.CreateMonthlySubCategoryBudgetId(d, "Category/__Groceries__");
        Assert.Equal("MCB/2026-08/Category/__Groceries__", id);
    }

    [Fact]
    public void CreateTransferPayeeId_Format()
    {
        Assert.Equal("Payee/Transfer:Account/abc123", _sut.CreateTransferPayeeId("Account/abc123"));
    }

    [Fact]
    public void CreateShortUid_PrefixAndLength()
    {
        string id = _sut.CreateShortUid("Tx-", 8);
        Assert.StartsWith("Tx-", id);
        Assert.Equal(3 + 8, id.Length);
    }

    [Fact]
    public void CreateMatchedTransactionId_RoundTrip()
    {
        const string parent = "Transaction/abc";
        const string child = "Transaction/xyz";
        string matched = _sut.CreateMatchedTransactionId(parent, child);
        Assert.Equal("MT/Transaction/abc/MatchedTransaction/Transaction/xyz", matched);
        string original = _sut.GetOriginalTransactionIdFromMatchedTransactionId(matched);
        Assert.Equal(child, original);
    }

    [Fact]
    public void GetOriginalTransactionId_ThrowsOnMissingPrefix()
    {
        Assert.Throws<InvalidOperationException>(() =>
            _sut.GetOriginalTransactionIdFromMatchedTransactionId("bad-id")
        );
    }

    [Fact]
    public void CreateTransactionIdForEnteredScheduledTransaction_FindsFree()
    {
        var existing = new HashSet<string> { "S1_2026-08-23_0", "S1_2026-08-23_1" };
        string id = _sut.CreateTransactionIdForEnteredScheduledTransaction(
            "S1",
            new DateWithoutTime(2026, 7, 23),
            existing.Contains
        );
        Assert.Equal("S1_2026-08-23_2", id);
    }

    [Fact]
    public void CreateAllAccountsId_And_BuiltIns()
    {
        Assert.Equal("Account/__ALL__", _sut.CreateAllAccountsId());
        Assert.Equal(
            "MasterCategory/__Hidden__",
            _sut.CreateBuiltInMasterCategoryId("HiddenMastercategory")
        );
        Assert.Equal("Category/__Split__", _sut.CreateBuiltInSubCategoryId("SplitSubCategory"));
    }

    [Fact]
    public void CreateSubCategoryIdForPreYabaDebtAccount_Format()
    {
        Assert.Equal(
            "Category/PreYabaDebt/Account/xyz",
            _sut.CreateSubCategoryIdForPreYabaDebtAccount("Account/xyz")
        );
    }
}
