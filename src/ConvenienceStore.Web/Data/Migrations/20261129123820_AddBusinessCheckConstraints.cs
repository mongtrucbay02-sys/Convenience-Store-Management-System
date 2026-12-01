using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConvenienceStore.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBusinessCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "ck_pn_tong_tien",
                schema: "smartmart",
                table: "phieu_nhap",
                sql: "(tong_tien >= 0)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_ctpn_gia_nhap",
                schema: "smartmart",
                table: "ct_phieu_nhap",
                sql: "(gia_nhap >= 0)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_ctpn_so_luong_max",
                schema: "smartmart",
                table: "ct_phieu_nhap",
                sql: "(so_luong <= 2147483647)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_ctdt_don_gia_thuc_tra",
                schema: "smartmart",
                table: "ct_phieu_doi_tra",
                sql: "(don_gia_thuc_tra >= 0)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_cthd_gia_hop_le",
                schema: "smartmart",
                table: "ct_hoa_don",
                sql: "(don_gia > 0 AND don_gia % 100 = 0 AND giam_don_vi >= 0)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_ctgh_gia_hop_le",
                schema: "smartmart",
                table: "ct_gio_hang",
                sql: "(don_gia > 0 AND don_gia % 100 = 0 AND giam_don_vi >= 0)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_pn_tong_tien",
                schema: "smartmart",
                table: "phieu_nhap");

            migrationBuilder.DropCheckConstraint(
                name: "ck_ctpn_gia_nhap",
                schema: "smartmart",
                table: "ct_phieu_nhap");

            migrationBuilder.DropCheckConstraint(
                name: "ck_ctpn_so_luong_max",
                schema: "smartmart",
                table: "ct_phieu_nhap");

            migrationBuilder.DropCheckConstraint(
                name: "ck_ctdt_don_gia_thuc_tra",
                schema: "smartmart",
                table: "ct_phieu_doi_tra");

            migrationBuilder.DropCheckConstraint(
                name: "ck_cthd_gia_hop_le",
                schema: "smartmart",
                table: "ct_hoa_don");

            migrationBuilder.DropCheckConstraint(
                name: "ck_ctgh_gia_hop_le",
                schema: "smartmart",
                table: "ct_gio_hang");
        }
    }
}
