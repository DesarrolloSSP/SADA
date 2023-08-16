using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Pruebas
{
    [System.Web.Script.Services.ScriptService]
    public partial class ProgressBar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        static BackgroundWorker _bw;
        public static int Percent { get; set; }

        protected void Button1_Click(object sender, EventArgs e)
        {
            _bw = new BackgroundWorker
            {
                WorkerReportsProgress = true,
                WorkerSupportsCancellation = true
            };
            _bw.DoWork += bw_DoWork;
            _bw.ProgressChanged += bw_ProgressChanged;
            _bw.RunWorkerCompleted += bw_RunWorkerCompleted;

            _bw.RunWorkerAsync();
        }

        void bw_DoWork(object sender, DoWorkEventArgs e)
        {

            for (int i = 0; i <= 100; i += 20)
            {
                if (_bw.CancellationPending) { e.Cancel = true; return; }
                _bw.ReportProgress(i);
                Thread.Sleep(1000);
            }
            e.Result = 123;
        }

        void bw_RunWorkerCompleted(object sender,
                                           RunWorkerCompletedEventArgs e)
        {
            percentage.Text = "Complete: " + e.Result;      // from DoWork
        }

        void bw_ProgressChanged(object sender,
                                        ProgressChangedEventArgs e)
        {
            Percent = e.ProgressPercentage;
        }

        [WebMethod]
        public static int GetData()
        {
            return Percent;
        }
    }
}