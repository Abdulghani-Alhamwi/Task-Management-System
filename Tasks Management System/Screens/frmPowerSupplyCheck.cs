using System;
using System.Diagnostics;
using System.Media;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace To_Do_List_Project.Screens
{
    public partial class frmPowerSupplyCheck : Form
    {
        Form _frmProgramLifeControl , _frmMainForm;
        bool _CloseProgram = true;
        CancellationTokenSource _BatteryContinuationCheckCancelToken;
        CancellationToken _CancelToken;
        public frmPowerSupplyCheck(Form frmProgramLife,frmMainScreen frmMain)
        {
            InitializeComponent();
            _frmProgramLifeControl = frmProgramLife;
            _frmMainForm = frmMain;

            _BatteryContinuationCheckCancelToken = new CancellationTokenSource();
            _CancelToken = _BatteryContinuationCheckCancelToken.Token;

            Task.Run(() =>
            {
                while (true)
                {
                    PowerStatus powerStatus = SystemInformation.PowerStatus;
                    byte BatterLevel = (byte)(powerStatus.BatteryLifePercent * 100);

                    Task.Delay(10000);

                    lblBatteryLevel.Text = $"Battery Level : {BatterLevel}%";
                }
            }
            , _CancelToken);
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
            if(_CloseProgram)
                _frmProgramLifeControl.Close();
        }

        CancellationTokenSource _HibernateTasksTokenSource;
        CancellationToken _HibernateTasksCancelToken;

        private void chkHibernateBasedOnBatterLevel_CheckedChanged(object sender, EventArgs e)
        {
            PowerStatus powerStatus;
            byte BatterLevel;

            if (chkHibernateBasedOnBatterLevel.Checked)
            {
                _HibernateTasksTokenSource = new CancellationTokenSource();
                _HibernateTasksCancelToken = _HibernateTasksTokenSource.Token;

                Task.Run(() =>
                {
                    while (true)
                    {
                        powerStatus = SystemInformation.PowerStatus;
                        BatterLevel = (byte)(powerStatus.BatteryLifePercent * 100);

                        lblBatteryLevel.Text = $"Battery Level : {BatterLevel}%";

                        Task.Delay(10000);

                        if (BatterLevel < 21 && (powerStatus.PowerLineStatus == PowerLineStatus.Offline))
                        {
                            Process.Start("shutdown.exe", "/h");
                            break;
                        }
                    }
                }
                , _HibernateTasksCancelToken);
            }

            else
            {
                _HibernateTasksTokenSource.Cancel();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            _CloseProgram = false;
            IsCheckActive = false;
            _HibernateTasksTokenSource?.Cancel();
            _BatteryContinuationCheckCancelToken.Cancel();

            _frmMainForm.Show();
            this.Hide();
            Task.Run(() => { 
                Task.Delay(5000);
                this.Close(); });
        }
    }
}
