using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using u;
using u.forms.control.form;

namespace extension
{
    public partial class formAdvanced2 :  form3
    {
        public enum Result
        {
            none = 0,
            ok = 1
        }
        public Result r;



        public formAdvanced2()
        {
            InitializeComponent();
            this.pm.MouseDown += fMouseDown;
            this.pi.MouseDown += fMouseDown;
            this.pi2.MouseDown += fMouseDown;
            this.pi3.MouseDown += fMouseDown;
            this.pi4.MouseDown += fMouseDown;
            cbiTryCheckedChanged(null, null);

            {
                var x = this.xControl();
                x.s.xs[0] = x.s.xs[1] = 0.9609803444828163;
            }

            init();
        }


        












        

        private void formAdvancedFormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.UserClosing) { r = Result.none; return; }
            if (r != Result.ok) return;

            try
            {
                
            }
            catch (Exception)
            {
                r = Result.none;
                e.Cancel = true;
            }
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys != Keys.None || keyData != Keys.Escape) return base.ProcessDialogKey(keyData);
            r = Result.none;
            this.Close();
            return true;
        }




        private void buttonOkClick(object sender, EventArgs e)
        {
            r = Result.ok;
            this.Close();
        }

        private void cbiTryCheckedChanged(object sender, EventArgs e) => pi2.Enabled = cbiTry.Checked;
    }
}
