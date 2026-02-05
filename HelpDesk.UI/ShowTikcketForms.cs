using HelpDesk.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HelpDesk.UI
{

    public partial class ShowTikcketForms : Form
    {
        private readonly ITicketService _ticketService;
        public ShowTikcketForms(ITicketService ticketService)
        {
            InitializeComponent();
            _ticketService = ticketService;
        }
        private void LoadTickets()
        {
            dgTickets.AutoGenerateColumns = true;
            dgTickets.DataSource = _ticketService.GetAll(null, null, null).ToList();
            dgTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgTickets.ReadOnly = true;
            dgTickets.AllowUserToAddRows = false;
        }

        private void ShowTikcketForms_Load(object sender, EventArgs e)
        {
            LoadTickets();
        }
    }
}
