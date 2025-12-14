using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlightOperationManager
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void btnCrewManagement_Click(object sender, EventArgs e)
        {
            // Kişi 3'ün Form'undan yeni bir "nesne" (örnek) yarat:
            CrewManagementForm crewForm = new CrewManagementForm();
            crewForm.Show();
        }

        private void btnReporting_Click(object sender, EventArgs e)
        {
            ////Kişi 5 Form'undan yeni bir "nesne" (örnek) yarat:
            ReportingForm reportingForm = new ReportingForm();
            reportingForm.Show();
        }

        private void btnFlightManagement_Click(object sender, EventArgs e)
        {
            // Kişi 2'nin Form'undan yeni bir "nesne" (örnek) yarat:
            FlightManagementForm flightForm = new FlightManagementForm();
            flightForm.Show();
        }

        private void btnOperationTracking_Click(object sender, EventArgs e)
        {
            //Kişi 4 unForm'undan yeni bir "nesne" (örnek) yarat:
            OperationTrackingForm operationform = new OperationTrackingForm();
            operationform.Show();
        }
    }
}
