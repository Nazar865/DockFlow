using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DockFlow.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameTablesToPlural : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderAlert_Orders_OrderId",
                table: "OrderAlert");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderCargoLine_Orders_OrderId",
                table: "OrderCargoLine");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderCargoLine_UnitType_UnitTypeId",
                table: "OrderCargoLine");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderOperation_Orders_OrderId",
                table: "OrderOperation");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderOperation_UnitType_UnitTypeId",
                table: "OrderOperation");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderReference_Orders_OrderId",
                table: "OrderReference");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Carrier_CarrierId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderSupply_Orders_OrderId",
                table: "OrderSupply");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderSupply_Supply_SupplyId",
                table: "OrderSupply");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UnitType",
                table: "UnitType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Supply",
                table: "Supply");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderSupply",
                table: "OrderSupply");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderReference",
                table: "OrderReference");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderOperation",
                table: "OrderOperation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderCargoLine",
                table: "OrderCargoLine");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderAlert",
                table: "OrderAlert");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Carrier",
                table: "Carrier");

            migrationBuilder.RenameTable(
                name: "UnitType",
                newName: "UnitTypes");

            migrationBuilder.RenameTable(
                name: "Supply",
                newName: "Supplies");

            migrationBuilder.RenameTable(
                name: "OrderSupply",
                newName: "OrderSupplies");

            migrationBuilder.RenameTable(
                name: "OrderReference",
                newName: "OrderReferences");

            migrationBuilder.RenameTable(
                name: "OrderOperation",
                newName: "OrderOperations");

            migrationBuilder.RenameTable(
                name: "OrderCargoLine",
                newName: "OrderCargoLines");

            migrationBuilder.RenameTable(
                name: "OrderAlert",
                newName: "OrderAlerts");

            migrationBuilder.RenameTable(
                name: "Carrier",
                newName: "Carriers");

            migrationBuilder.RenameIndex(
                name: "IX_OrderSupply_SupplyId",
                table: "OrderSupplies",
                newName: "IX_OrderSupplies_SupplyId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderSupply_OrderId",
                table: "OrderSupplies",
                newName: "IX_OrderSupplies_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderReference_OrderId",
                table: "OrderReferences",
                newName: "IX_OrderReferences_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderOperation_UnitTypeId",
                table: "OrderOperations",
                newName: "IX_OrderOperations_UnitTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderOperation_OrderId",
                table: "OrderOperations",
                newName: "IX_OrderOperations_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderCargoLine_UnitTypeId",
                table: "OrderCargoLines",
                newName: "IX_OrderCargoLines_UnitTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderCargoLine_OrderId",
                table: "OrderCargoLines",
                newName: "IX_OrderCargoLines_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderAlert_OrderId",
                table: "OrderAlerts",
                newName: "IX_OrderAlerts_OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UnitTypes",
                table: "UnitTypes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Supplies",
                table: "Supplies",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderSupplies",
                table: "OrderSupplies",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderReferences",
                table: "OrderReferences",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderOperations",
                table: "OrderOperations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderCargoLines",
                table: "OrderCargoLines",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderAlerts",
                table: "OrderAlerts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Carriers",
                table: "Carriers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderAlerts_Orders_OrderId",
                table: "OrderAlerts",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderCargoLines_Orders_OrderId",
                table: "OrderCargoLines",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderCargoLines_UnitTypes_UnitTypeId",
                table: "OrderCargoLines",
                column: "UnitTypeId",
                principalTable: "UnitTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderOperations_Orders_OrderId",
                table: "OrderOperations",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderOperations_UnitTypes_UnitTypeId",
                table: "OrderOperations",
                column: "UnitTypeId",
                principalTable: "UnitTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderReferences_Orders_OrderId",
                table: "OrderReferences",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Carriers_CarrierId",
                table: "Orders",
                column: "CarrierId",
                principalTable: "Carriers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderSupplies_Orders_OrderId",
                table: "OrderSupplies",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderSupplies_Supplies_SupplyId",
                table: "OrderSupplies",
                column: "SupplyId",
                principalTable: "Supplies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderAlerts_Orders_OrderId",
                table: "OrderAlerts");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderCargoLines_Orders_OrderId",
                table: "OrderCargoLines");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderCargoLines_UnitTypes_UnitTypeId",
                table: "OrderCargoLines");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderOperations_Orders_OrderId",
                table: "OrderOperations");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderOperations_UnitTypes_UnitTypeId",
                table: "OrderOperations");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderReferences_Orders_OrderId",
                table: "OrderReferences");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Carriers_CarrierId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderSupplies_Orders_OrderId",
                table: "OrderSupplies");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderSupplies_Supplies_SupplyId",
                table: "OrderSupplies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UnitTypes",
                table: "UnitTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Supplies",
                table: "Supplies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderSupplies",
                table: "OrderSupplies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderReferences",
                table: "OrderReferences");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderOperations",
                table: "OrderOperations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderCargoLines",
                table: "OrderCargoLines");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderAlerts",
                table: "OrderAlerts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Carriers",
                table: "Carriers");

            migrationBuilder.RenameTable(
                name: "UnitTypes",
                newName: "UnitType");

            migrationBuilder.RenameTable(
                name: "Supplies",
                newName: "Supply");

            migrationBuilder.RenameTable(
                name: "OrderSupplies",
                newName: "OrderSupply");

            migrationBuilder.RenameTable(
                name: "OrderReferences",
                newName: "OrderReference");

            migrationBuilder.RenameTable(
                name: "OrderOperations",
                newName: "OrderOperation");

            migrationBuilder.RenameTable(
                name: "OrderCargoLines",
                newName: "OrderCargoLine");

            migrationBuilder.RenameTable(
                name: "OrderAlerts",
                newName: "OrderAlert");

            migrationBuilder.RenameTable(
                name: "Carriers",
                newName: "Carrier");

            migrationBuilder.RenameIndex(
                name: "IX_OrderSupplies_SupplyId",
                table: "OrderSupply",
                newName: "IX_OrderSupply_SupplyId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderSupplies_OrderId",
                table: "OrderSupply",
                newName: "IX_OrderSupply_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderReferences_OrderId",
                table: "OrderReference",
                newName: "IX_OrderReference_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderOperations_UnitTypeId",
                table: "OrderOperation",
                newName: "IX_OrderOperation_UnitTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderOperations_OrderId",
                table: "OrderOperation",
                newName: "IX_OrderOperation_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderCargoLines_UnitTypeId",
                table: "OrderCargoLine",
                newName: "IX_OrderCargoLine_UnitTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderCargoLines_OrderId",
                table: "OrderCargoLine",
                newName: "IX_OrderCargoLine_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderAlerts_OrderId",
                table: "OrderAlert",
                newName: "IX_OrderAlert_OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UnitType",
                table: "UnitType",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Supply",
                table: "Supply",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderSupply",
                table: "OrderSupply",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderReference",
                table: "OrderReference",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderOperation",
                table: "OrderOperation",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderCargoLine",
                table: "OrderCargoLine",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderAlert",
                table: "OrderAlert",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Carrier",
                table: "Carrier",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderAlert_Orders_OrderId",
                table: "OrderAlert",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderCargoLine_Orders_OrderId",
                table: "OrderCargoLine",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderCargoLine_UnitType_UnitTypeId",
                table: "OrderCargoLine",
                column: "UnitTypeId",
                principalTable: "UnitType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderOperation_Orders_OrderId",
                table: "OrderOperation",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderOperation_UnitType_UnitTypeId",
                table: "OrderOperation",
                column: "UnitTypeId",
                principalTable: "UnitType",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderReference_Orders_OrderId",
                table: "OrderReference",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Carrier_CarrierId",
                table: "Orders",
                column: "CarrierId",
                principalTable: "Carrier",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderSupply_Orders_OrderId",
                table: "OrderSupply",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderSupply_Supply_SupplyId",
                table: "OrderSupply",
                column: "SupplyId",
                principalTable: "Supply",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
