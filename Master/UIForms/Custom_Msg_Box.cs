using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Master.UIForms
{
    public partial class Custom_Msg_Box : Form
    {
      
    
        public Custom_Msg_Box(string message, string title)
        {
            Text = title;
            Size = new System.Drawing.Size(400, 250); // Set desired size
            StartPosition = FormStartPosition.CenterScreen;

            Label lblMessage = new Label()
            {
                Text = message,
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Segoe UI", 12),
            };

            Button btnOK = new Button()
            {
                Text = "OK",
                Dock = DockStyle.Bottom,
                Height = 40,
            };
            btnOK.Click += (s, e) => this.Close();

            Controls.Add(lblMessage);
            Controls.Add(btnOK);
            Button bt_Cnc = new Button()
            {
                Text = "Cancel",
                Dock = DockStyle.Bottom,
                Height = 40,
            };
            btnOK.Click += (s, e) => this.Close();

            Controls.Add(lblMessage);
            Controls.Add(btnOK);
        }

        public static void Show(string message, string title = "Message")
        {
            new Custom_Msg_Box(message, title).ShowDialog();
        }
    }

}

