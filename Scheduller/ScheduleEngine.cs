using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using POPS.Model;

namespace POPS.Scheduller
{
    public class ScheduleEngine
    {
        private readonly string connString = "Server=misdb.wright.edu;Database=w054ixd_POPS;Uid=w054ixd;Pwd=vhYx2osqVSI;";


        public async Task GenerateDailySchedule(DateTime date)
        {
            var employees = GetProductionEmployees();
            var jobs = GetPendingJobs();

            using var conn = new MySqlConnection(connString);
            await conn.OpenAsync();

            int scheduleId = GetNextScheduleId(conn);

            int lineNo = 1;

            foreach (var group in SplitJobs(jobs, employees.Count))
            {
                string lineName = $"LINE-{lineNo}";

                TimeSpan start = new TimeSpan(8, 0, 0);
                TimeSpan end = start;

                // 1. INSERT INTO SCHEDULES
                var insertSchedule = @"
                INSERT INTO SCHEDULES
                (SCHEDULE_ID, PRODUCTION_LINE, SCHEDULE_DATE, STARTTIME, ENDTIME)
                VALUES (@id, @line, @date, @start, @end)";

                var cmd = new MySqlCommand(insertSchedule, conn);
                cmd.Parameters.AddWithValue("@id", scheduleId);
                cmd.Parameters.AddWithValue("@line", lineName);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", start);
                await cmd.ExecuteNonQueryAsync();

                foreach (var job in group)
                {
                    int teamSize = Math.Min(3, employees.Count);

                    var assigned = employees.Take(teamSize).ToList();

                    double jobTime = job.WorkHours / (double)teamSize;

                    TimeSpan jobStart = end;
                    TimeSpan jobEnd = jobStart.Add(TimeSpan.FromHours(jobTime));

                    // 2. INSERT EMPLOYEE_SCHEDULE
                    foreach (var emp in assigned)
                    {
                        var insertEmp = @"
                        INSERT INTO EMPLOYEE_SCHEDULE
                        (EMP_ID, SCHEDULE_ID, HOURS_START, HOURS_END, ASSIGNED_ROLE)
                        VALUES (@emp, @sid, @start, @end, @role)";

                        var cmdEmp = new MySqlCommand(insertEmp, conn);
                        cmdEmp.Parameters.AddWithValue("@emp", emp.EmpId);
                        cmdEmp.Parameters.AddWithValue("@sid", scheduleId);
                        cmdEmp.Parameters.AddWithValue("@start", jobStart);
                        cmdEmp.Parameters.AddWithValue("@end", jobEnd);
                        cmdEmp.Parameters.AddWithValue("@role", "Production Worker");

                        await cmdEmp.ExecuteNonQueryAsync();
                    }

                    end = jobEnd;
                }

                // 3. UPDATE END TIME
                var update = @"
                UPDATE SCHEDULES
                SET ENDTIME = @end
                WHERE SCHEDULE_ID = @id";

                var cmdUpdate = new MySqlCommand(update, conn);
                cmdUpdate.Parameters.AddWithValue("@end", end);
                cmdUpdate.Parameters.AddWithValue("@id", scheduleId);
                await cmdUpdate.ExecuteNonQueryAsync();

                scheduleId++;
                lineNo++;
            }
        }
        private List<Employee> GetProductionEmployees()
        {
            var list = new List<Employee>();

            using var conn = new MySqlConnection(connString);
            conn.Open();

            var cmd = new MySqlCommand("SELECT EMP_ID FROM EMPLOYEE WHERE DEPARTMENT='Production'", conn);
            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Employee { EmpId = reader.GetInt32(0) });
            }

            return list;
        }

        private List<Job> GetPendingJobs()
        {
            var list = new List<Job>();

            using var conn = new MySqlConnection(connString);
            conn.Open();

            var query = @"
            SELECT oli.ORDER_ID, p.PRODUCT_ID,
                   (p.Production_Time * oli.QUANTITIY)
            FROM ORDERS o
            JOIN ORDER_LINE_ITEM oli ON o.ORDER_ID = oli.ORDER_ID
            JOIN PRODUCT p ON p.PRODUCT_ID = oli.PRODUCT_ID
            WHERE o.ORDERSTATUS IN ('Pending','Processing')";

            var cmd = new MySqlCommand(query, conn);
            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Job
                {
                    OrderId = reader.GetInt32(0),
                    ProductId = reader.GetInt32(1),
                    WorkHours = reader.GetInt32(2)
                });
            }

            return list;
        }

        private int GetNextScheduleId(MySqlConnection conn)
        {
            var cmd = new MySqlCommand("SELECT IFNULL(MAX(SCHEDULE_ID), 1000) + 1 FROM SCHEDULES", conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private List<List<Job>> SplitJobs(List<Job> jobs, int employeeCount)
        {
            int lines = Math.Max(1, employeeCount / 3);

            return jobs
                .Select((j, i) => new { j, i })
                .GroupBy(x => x.i % lines)
                .Select(g => g.Select(x => x.j).ToList())
                .ToList();
        }
    }
}
