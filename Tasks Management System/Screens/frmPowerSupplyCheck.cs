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
        private byte _BatteryLevelForHibernate;

        public frmPowerSupplyCheck(Form frmProgramLife, frmMainScreen frmMain)
        {
            InitializeComponent();
            _frmProgramLifeControl = frmProgramLife;
            _frmMainForm = frmMain;

            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Tick += (s, e) =>
            {
                PowerStatus powerStatus = SystemInformation.PowerStatus;
                byte BatteryLevel = (byte)(powerStatus.BatteryLifePercent * 100);

                lblBatteryLevel.Text = $"Battery Level : {BatteryLevel}%";
            }
            ;

            t.Interval = 50;
            t.Start();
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
            byte BatteryLevel;

            if (chkHibernateBasedOnBatterLevel.Checked)
            {
                _HibernateTasksTokenSource = new CancellationTokenSource();
                _HibernateTasksCancelToken = _HibernateTasksTokenSource.Token;

                Task.Run(async () =>
                {
                    while (true)
                    {
                        powerStatus = SystemInformation.PowerStatus;

                        await Task.Delay(3500);

                        BatteryLevel = (byte)(powerStatus.BatteryLifePercent * 100);

                        if ((BatteryLevel <= _BatteryLevelForHibernate) && (powerStatus.PowerLineStatus == PowerLineStatus.Offline))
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

        private void frmPowerSupplyCheck_Load(object sender, EventArgs e)
        {
            cbBatteryLevels.SelectedIndex = 0;
        }

        private void cbBatteryLevels_SelectedIndexChanged(object sender, EventArgs e)
        {
            _BatteryLevelForHibernate = Convert.ToByte(cbBatteryLevels.SelectedItem);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            _HibernateTasksTokenSource?.Cancel();
            
            _CloseProgram = false;
            IsCheckActive = false;

            _frmMainForm.Show();

            this.Close();
        }
    }
}
