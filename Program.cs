using System;
using System.Windows.Forms;

namespace my_executor
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // ดักจับ Error ขั้นเด็ดขาดก่อนโปรแกรมจะดับ
            AppDomain.CurrentDomain.UnhandledException += (s, e) => 
                MessageBox.Show("พบ Error ร้ายแรง:\n" + e.ExceptionObject.ToString(), "โปรแกรมพัง!");

            try
            {
                ApplicationConfiguration.Initialize();
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                // ถ้าหา DLL ไม่เจอ หรือ Bit ไม่ตรง มันจะเด้งบอกที่นี่ครับ
                MessageBox.Show("สาเหตุที่เปิดไม่ได้:\n" + ex.Message, "Fatal Error");
            }
        }
    }
}