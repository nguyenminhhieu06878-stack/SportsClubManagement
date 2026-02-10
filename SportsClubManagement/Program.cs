using System;
using System.IO;
using System.Windows.Forms;
using SportsClubManagement.Forms;

namespace SportsClubManagement
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // Nếu có tham số --test thì chạy test CRUD
            if (args.Length > 0 && args[0] == "--test")
            {
                TestCRUD.RunTests();
                return;
            }

            // Nếu có tham số --seed thì thêm dữ liệu mẫu
            if (args.Length > 0 && args[0] == "--seed")
            {
                SeedData.AddSampleData();
                Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
                Console.ReadKey();
                return;
            }

            // Nếu có tham số --reindex thì sắp xếp lại ID
            if (args.Length > 0 && args[0] == "--reindex")
            {
                Console.WriteLine("========================================");
                Console.WriteLine("SẮP XẾP LẠI TẤT CẢ ID TỪ 1");
                Console.WriteLine("========================================");
                Console.WriteLine();
                Console.WriteLine("LƯU Ý: Tất cả dữ liệu điểm danh sẽ bị xóa!");
                Console.WriteLine();

                try
                {
                    Data.DatabaseHelper db = new Data.DatabaseHelper();
                    
                    Console.WriteLine("1. Đang xóa tất cả dữ liệu điểm danh...");
                    db.DeleteAllAttendance();
                    Console.WriteLine("   ✓ Đã xóa Attendance");
                    
                    Console.WriteLine();
                    Console.WriteLine("2. Đang sắp xếp Sports...");
                    db.ReindexSports();
                    Console.WriteLine("   ✓ Sports: 1, 2, 3...");
                    
                    Console.WriteLine();
                    Console.WriteLine("3. Đang sắp xếp Members...");
                    db.ReindexMembers();
                    Console.WriteLine("   ✓ Members: 1, 2, 3...");
                    
                    Console.WriteLine();
                    Console.WriteLine("4. Đang sắp xếp Schedules...");
                    db.ReindexSchedules();
                    Console.WriteLine("   ✓ Schedules: 1, 2, 3...");
                    
                    Console.WriteLine();
                    Console.WriteLine("========================================");
                    Console.WriteLine("HOÀN TẤT! TẤT CẢ ID ĐÃ ĐƯỢC SẮP XẾP TỪ 1");
                    Console.WriteLine("========================================");
                }
                catch (Exception ex)
                {
                    Console.WriteLine();
                    Console.WriteLine("LỖI: " + ex.Message);
                }
                
                Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
                Console.ReadKey();
                return;
            }

            try
            {
                File.WriteAllText("debug.log", "Starting application...\n");
                
                Application.EnableVisualStyles();
                File.AppendAllText("debug.log", "EnableVisualStyles OK\n");
                
                Application.SetCompatibleTextRenderingDefault(false);
                File.AppendAllText("debug.log", "SetCompatibleTextRenderingDefault OK\n");
                
                File.AppendAllText("debug.log", "Creating MainForm...\n");
                var form = new SportsClubManagement.Forms.MainForm();
                File.AppendAllText("debug.log", "MainForm created OK\n");
                
                Application.Run(form);
                File.AppendAllText("debug.log", "Application.Run completed\n");
            }
            catch (Exception ex)
            {
                string errorMsg = $"FATAL ERROR:\n{ex.GetType().Name}\n{ex.Message}\n\nStack:\n{ex.StackTrace}";
                File.WriteAllText("error.log", errorMsg);
                MessageBox.Show(errorMsg, "Lỗi nghiêm trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
