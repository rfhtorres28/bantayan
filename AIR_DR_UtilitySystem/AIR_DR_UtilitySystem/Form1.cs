using AIR_DR_UtilitySystem.Service;
using AIR_DR_UtilitySystem.Data;
using AIR_DR_UtilitySystem.Models;
using Microsoft.EntityFrameworkCore;
using MainTimer = System.Windows.Forms.Timer;
using ThreadTimer = System.Threading.Timer;
using System.Diagnostics;
using Newtonsoft.Json;

namespace AIR_DR_UtilitySystem
{
    public partial class Form1 : Form
    {

        private MainTimer? displayTimer;
        private ThreadTimer? drOperationsTimer;
        private int countDown = 0;

        // UI Generated
        public Form1()
        {
            InitializeComponent();
        }


        // This runs when the UI Form opens
        private async void Form1_Load(object sender, EventArgs e)
        {

            // Run these process on background threads 
            drOperationsTimer = new ThreadTimer(async _ => await SendEmailDRFirstApprover(), null, 0, 3600000);


            // Setup the Display Timer
            displayTimer = new MainTimer();
            displayTimer.Interval = 1000;
            displayTimer.Tick += DisplayTimer_Tick;
            displayTimer.Start();

        }

        private void DisplayTimer_Tick(object sender, EventArgs e)
        {
            countDown--;

            if (countDown <= 0)
            {
                countDown = 3600;
            }

            label1.Text = $"Refresh in {countDown}s..";

        }


        private async Task SendEmailDRFirstApprover()
        {

            var ieFastrakDB = new IeFastrakContext();

            var claims = await ieFastrakDB.ClaimsDrmasters.Where(u => u.OperationsapproverIsemail == "N").ToListAsync();
            
            List<Task> tasks = new List<Task>();

            if (claims.Count > 0)
            {
                foreach (var claim in claims)
                {
                    // Run each Email Sending in a Parallel Manner (Background Thread)
                    tasks.Add(Task.Run(async () =>
                    {   
                        // Create independent Database Connection for each iteration then dispose it after
                        using (var hrisEmployeeDB = new HrisdbContext())
                        using (var ieFastrak = new IeFastrakContext())
                        {
                            var employeeInfo = await hrisEmployeeDB.VHrisEmployees.Where(u => u.EmplId == claim.Operationsapprover).FirstOrDefaultAsync();
                            var claimRecord = ieFastrak.ClaimsDrmasters.Where(u => u.Drno == claim.Drno).FirstOrDefault();
                            

                            if (employeeInfo == null) return;

                            if (employeeInfo != null && employeeInfo.Emailadd != null)
                            {
                                string operationsName = await ieFastrak.AppUsers.Where(u => u.UserId == claimRecord.CreaBy).Select(n => n.UserName).FirstOrDefaultAsync();
                                string subject = $"{claimRecord!.Brancode} - {claimRecord!.Location} - Stock Transmittal";
                                string body = $@"<!DOCTYPE html>
                                                    <html>
                                                    <body>

                                                    <span>Dear Ma'am/Sir,</span><br><br>

                                                    <span>Good day! We send you a notification of turn over for your <b>approval</b>.</span><br><br>

                                                    <span>Please click <a href=""https://devtms.fastlogistics.com.ph"">&lt;&lt;HERE&gt;&gt;</a>  to view the details and approve transaction.</span><br><br>

                                                    <span>Best Regards,</span> <br>
                                                    <span>{operationsName}</span>
                                                    </body>
                                                    </html>";

                                EmailNotification.Result result = EmailNotification.SendEmailOperationsNotification(employeeInfo.Emailadd, body, subject);

                                // Update DR First Approver if email sending is success
                                if (result.success)
                                {
                                    if (claimRecord == null) return;

                                    claimRecord.OperationsapproverIsemail = "Y";
                                    claimRecord.OperationsapproverEmaildate = DateTime.Now;

                                    // Call listBox1 from the Main UI Thread
                                    this.BeginInvoke(() =>
                                    {
                                        listBox.Items.Add($"{claimRecord!.OperationsapproverEmaildate} - [FOR APPROVAL] email sent for {claimRecord.Drno} to approver {employeeInfo.EmployeeName2}");
                                    });

                                    ieFastrak.SaveChanges();
                                }
                            }


                        }



                    }));
                }
            }
            await Task.WhenAll(tasks);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
