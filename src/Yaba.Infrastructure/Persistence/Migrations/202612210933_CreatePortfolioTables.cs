using System.Data;
using FluentMigrator;

namespace Yaba.Infrastructure.Persistence.Migrations;

[Migration(202612210933)]
public class CreatePortfolioTables : Migration
{
    // csharpier-ignore
    public override void Up()
    {
        Create
            .Table("Portfolios")
            .WithColumn("Id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("Name").AsString(200).NotNullable();

        Create
            .Table("Holdings")
            .WithColumn("Id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("Name").AsString(200).NotNullable()
            .WithColumn("Currency").AsFixedLengthString(3).NotNullable()
            .WithColumn("Status").AsString(20).NotNullable()
            .WithColumn("PortfolioId").AsInt32().NotNullable()
                .ForeignKey("FK_Holdings_Portfolios_PortfolioId", "Portfolios", "Id")
                .OnDelete(Rule.Cascade);

        Create
            .Index("IX_Holdings_PortfolioId")
            .OnTable("Holdings")
            .OnColumn("PortfolioId");

        Create
            .Table("Snapshots")
            .WithColumn("Id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("Amount").AsDecimal(18, 4).NotNullable()
            .WithColumn("AsOf").AsString(35).NotNullable()
            .WithColumn("HoldingId").AsInt32().NotNullable()
                .ForeignKey("FK_Snapshots_Holdings_HoldingId", "Holdings", "Id")
                .OnDelete(Rule.Cascade);

        Create
            .Index("IX_Snapshots_HoldingId")
            .OnTable("Snapshots")
            .OnColumn("HoldingId").Ascending()
            .OnColumn("AsOf").Descending();
    }

    public override void Down()
    {
        Delete.Table("Snapshots");
        Delete.Table("Holdings");
        Delete.Table("Portfolios");
    }
}
