using DesignPatterns.Builder;

namespace DesignPatterns.Tests.Builder;

public class QueryBuilderTests
{
    private const string FullQuery =
        "SELECT Id, Name FROM Users WHERE Age > 18 ORDER BY Name DESC LIMIT 10";

    [Fact]
    public void Build_StepsInAnyOrder_ReturnsClausesInSqlOrder()
    {
        var sql = new QueryBuilder()
            .Limit(10).OrderBy("Name", desc: true).Where("Age > 18").From("Users").Select("Id", "Name")
            .Build();
        Assert.Equal(FullQuery, sql);
    }

    [Fact]
    public void Build_WithoutSelect_SelectsAllColumns() =>
        Assert.Equal("SELECT * FROM Users", new QueryBuilder().From("Users").Build());

    [Fact]
    public void Build_ManyConditions_JoinsWithAndKeepingOrGroups() =>
        Assert.Equal(
            "SELECT * FROM Users WHERE (Age > 18 OR IsVip = 1) AND (City = @city)",
            new QueryBuilder().From("Users").Where("Age > 18 OR IsVip = 1").Where("City = @city").Build());

    [Fact]
    public void Build_ManyOrderings_JoinsWithComma() =>
        Assert.Equal(
            "SELECT * FROM Users ORDER BY City, Name DESC",
            new QueryBuilder().From("Users").OrderBy("City").OrderBy("Name", desc: true).Build());

    [Fact]
    public void Build_WithoutFrom_Throws() =>
        Assert.Throws<InvalidOperationException>(() => new QueryBuilder().Select("Id").Build());

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Limit_NotPositive_Throws(int count) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new QueryBuilder().Limit(count));

    [Fact]
    public void Build_StepBuilder_ReturnsSameSql()
    {
        var sql = StepQueryBuilder.Select("Id", "Name")
            .From("Users").Where("Age > 18").OrderBy("Name", desc: true).Limit(10)
            .Build();
        Assert.Equal(FullQuery, sql);
    }

    // StepQueryBuilder.Select("Id").Build() không biên dịch được: IFromStep không có Build.
    [Fact]
    public void Select_StepBuilder_OffersOnlyFrom() =>
        Assert.Equal(["From"], typeof(IFromStep).GetMethods().Select(method => method.Name));
}
