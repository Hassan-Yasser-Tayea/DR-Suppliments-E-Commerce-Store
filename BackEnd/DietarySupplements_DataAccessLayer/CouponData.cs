using System;
using System.Data;
using DRSupplements_DAL.DTOs;
using Microsoft.Data.SqlClient;

namespace DRSupplements_DAL {
    public class CouponData {
        private readonly string _connectionString;
        public CouponData(string ConnectionString) {
            _connectionString = ConnectionString;
        }
        public CouponDTO GetCouponByID(int couponID) {
            CouponDTO coupon = null;

            using SqlConnection conn = new SqlConnection(_connectionString);
                try {
                    conn.Open();
                string Query = @"SELECT CouponID, Code,
                                DiscountPercent, StartDate,
                                EndDate, IsActive
                                FROM Coupons
                                WHERE CouponID = @CouponID
                                      AND IsActive = 1;";

                using SqlCommand cmd = new SqlCommand(Query, conn);
                        cmd.Parameters.AddWithValue("@CouponID", couponID);

                using SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows) {
                                while (reader.Read()) {
                                        coupon = new CouponDTO {
                                            CouponID = Convert.ToInt32(reader["CouponID"]),
                                            Code = reader["Code"].ToString(),
                                            DiscountPercent = Convert.ToDecimal(reader["DiscountPercent"]),
                                            StartDate = Convert.ToDateTime(reader["StartDate"]),
                                            EndDate = Convert.ToDateTime(reader["EndDate"]),
                                            IsActive = Convert.ToBoolean(reader["IsActive"])
                                        };
                                }
                            }
                return coupon;
                }
                catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
        public int AddCoupon(CouponDTO coupon) {
            int newCouponId = 0;

            using SqlConnection connection = new SqlConnection(_connectionString);
                try {
                    connection.Open();

                string Query = @"INSERT INTO Coupons (Code, DiscountPercent,
						          StartDate, EndDate, IsActive)
                                VALUES (@Code, @DiscountPercent,
		                            GETDATE(), @EndTime, 1);";

                using SqlCommand command = new SqlCommand(Query, connection);

                        command.Parameters.Add(new SqlParameter("@Code", SqlDbType.NVarChar, 50)).Value = coupon.Code;
                        command.Parameters.Add(new SqlParameter("@DiscountPercent", SqlDbType.Decimal)).Value = coupon.DiscountPercent;
                        command.Parameters.Add(new SqlParameter("@EndTime", SqlDbType.DateTime)).Value = coupon.EndDate;

                        newCouponId = Convert.ToInt32(command.ExecuteScalar());
                return newCouponId;
            }
            catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
        public bool DeactivateCoupon(int couponID) {

            using SqlConnection conn = new SqlConnection(_connectionString);
                try {
                    conn.Open();
                string Query = @"UPDATE Coupons
                                SET IsActive = 0
                                WHERE CouponID = @CouponID and IsActive =1;";
                using SqlCommand cmd = new SqlCommand(Query, conn);

                        cmd.Parameters.Add(new SqlParameter("@CouponID", SqlDbType.Int)).Value = couponID;

                int RowsAffected = cmd.ExecuteNonQuery();
                return RowsAffected > 0;
            }
            catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
    }
}
