using System;
using System.Media;
using System.Threading;
using System.Windows.Forms;

namespace To_Do_List_Project.Screens
{
    public partial class frmPowerSupplyCheck : Form
    {
        Form frmProgramLifeControl , frmMainForm;
        bool CloseProgram = true;
        public frmPowerSupplyCheck(Form frmProgramLife,frmMainScreen frmMain)
        {
            InitializeComponent();
            frmProgramLifeControl = frmProgramLife;
            frmMainForm = frmMain;  
        }

        bool IsCheckActive;

        void _CheckPowerLine()
        {
            Thread th = new Thread(() =>
            {
                bool pluggedIn = SystemInformation.PowerStatus.PowerLineStatus == PowerLineStatus.Online;
                bool IsPlayedAlready = false;
                SoundPlayer player = new SoundPlayer(@"C:\Windows\Media\Alarm01.wav");

                while (IsCheckActive)
                {
                    if (!IsPlayedAlready)
                    {
                        player.PlayLooping();
                        IsPlayedAlready = true;
                    }

                    pluggedIn = SystemInformation.PowerStatus.PowerLineStatus == PowerLineStatus.Online;

                    if(pluggedIn)
                    {
                        player.Stop();
                        IsPlayedAlready = false;
                    }
                }

                player.Stop();
            });

            th.Start();
        }

        private void btnStartCheck_Click(object sender, EventArgs e)
        {
            if (IsCheckActive)
                return;

            IsCheckActive = true;
            _CheckPowerLine();
        }

        private void btnStopCheck_Click(object sender, EventArgs e)
        {
            if (!IsCheckActive)
                return;

            IsCheckActive = false;
        }

        private void frmPowerCheck_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(CloseProgram)
                frmProgramLifeControl.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            CloseProgram = false;
            IsCheckActive = false;
            this.Close();
            frmMainForm.Show();
        }
    }
}
