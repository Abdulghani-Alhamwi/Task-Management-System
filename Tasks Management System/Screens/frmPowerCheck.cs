using System;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace To_Do_List_Project.Screens
{
    public partial class frmPowerCheck : Form
    {
        Form frmProgramLifeControl , frmMainForm;
        bool CloseProgram = true;
        public frmPowerCheck(Form frmProgramLife,frmMainScreen frmMain)
        {
            InitializeComponent();
            frmProgramLifeControl = frmProgramLife;
            frmMainForm = frmMain;  
        }

        bool IsCheckActive;
        SoundPlayer player = new SoundPlayer(@"C:\Windows\Media\Alarm01.wav");

        void _CheckPowerLine()
        {
            bool pluggedIn = SystemInformation.PowerStatus.PowerLineStatus == PowerLineStatus.Online;

            if (!pluggedIn)
            {
                player.PlayLooping();
            }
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
            player.Stop();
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
