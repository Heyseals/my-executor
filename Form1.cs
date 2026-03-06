using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading.Tasks; // เพิ่มสำหรับ Task.Delay
using VelocityAPI;

namespace my_executor
{
    public partial class Form1 : Form
    {
        private VelAPI velocity = null!;
        private bool IsInjected = false;

        public Form1()
        {
            InitializeComponent();
            SetupUI();

            // ใช้ Load แบบมั่นใจว่า API จะไม่พังตอนเปิด
            this.Load += async (s, e) => await LoadVelocityAPI();
        }

        private async Task LoadVelocityAPI()
        {
            try
            {
                // หน่วงเวลานิดหน่อยให้หน้าต่าง Form พร้อม 100%
                await Task.Delay(500);
                velocity = new VelAPI();
                velocity.StartCommunication();
            }
            catch (Exception ex)
            {
                MessageBox.Show("API Initialization Failed:\n" + ex.Message, "Error");
            }
        }

        private void SetupUI()
        {
            this.Text = "Velocity Executor - Stable Edition 2026";
            this.Size = new Size(500, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // กันคนลากขยายหน้าต่างแล้ว UI เพี้ยน

            RichTextBox richTextBox1 = new RichTextBox
            {
                Location = new Point(10, 10),
                Size = new Size(465, 250),
                Font = new Font("Consolas", 10),
                BackColor = Color.FromArgb(30, 30, 30), // ปรับสีให้ถนอมสายตา
                ForeColor = Color.White
            };

            Button btnInject = new Button
            {
                Text = "Inject",
                Location = new Point(10, 270),
                Size = new Size(110, 45),
                BackColor = Color.DarkSlateBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnInject.Click += async (s, e) =>
            {
                if (velocity == null) return;

                try
                {
                    var proc = Process.GetProcessesByName("RobloxPlayerBeta").FirstOrDefault();

                    if (proc != null)
                    {
                        btnInject.Text = "Injecting...";
                        btnInject.Enabled = false;

                        // ขั้นตอนสำคัญ: รอให้ Process นิ่งก่อนฉีด
                        await Task.Delay(1000);
                        await velocity.Attach(proc.Id);

                        IsInjected = true;
                        btnInject.Text = "Injected!";
                        MessageBox.Show("Successfully attached to Roblox!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Roblox not found! Please open the game first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        btnInject.Enabled = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Injection Crash: " + ex.Message);
                    btnInject.Enabled = true;
                    btnInject.Text = "Inject";
                }
            };

            Button btnExecute = new Button
            {
                Text = "Execute",
                Location = new Point(130, 270),
                Size = new Size(110, 45),
                BackColor = Color.DarkSlateBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnExecute.Click += (s, e) =>
            {
                if (!IsInjected)
                {
                    MessageBox.Show("Please Inject first!", "Notice");
                    return;
                }

                try
                {
                    velocity.Execute(richTextBox1.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Execution Error: " + ex.Message);
                }
            };

            this.Controls.Add(richTextBox1);
            this.Controls.Add(btnInject);
            this.Controls.Add(btnExecute);
        }
    }
}