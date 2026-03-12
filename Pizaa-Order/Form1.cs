using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizaa_Order
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        void SetToppingsValue(bool chkValue , short chkPrice , string Topping_Name)
        {
            Topping_Name = Topping_Name + ", " ;
            if(Toppings.Text == "No Toppings")
                Toppings.Text = "";
            int price = int.Parse(Price.Text.ToString());
            if (chkValue)
            {
                price += chkPrice;
                Toppings.Text += Topping_Name;
            }
            else
            {
                price -= chkPrice;
                Toppings.Text = Toppings.Text.Replace(Topping_Name, "");
                if (Toppings.Text == "")
                    Toppings.Text =  "No Toppings";
            }

            Price.Text = price.ToString();
        }
        void SetSizeValue(bool chkValue, short chkPrice ,string Size_Name)
        {
            int price = int.Parse(Price.Text.ToString());
            if (chkValue)
            {
                price += chkPrice;
                SizeName.Text = Size_Name;
            }
            else
            {
                price -= chkPrice;
            }

            Price.Text = price.ToString();
        }

        void SetWhereToEatValue(bool chkValue, short chkPrice, string whereToEat)
        {
            int price = int.Parse(Price.Text.ToString());
            if (chkValue)
            {
                price += chkPrice;
                WhereToEat.Text = whereToEat;
            }
            else
            {
                price -= chkPrice;
            }

            Price.Text = price.ToString();
        }
        

        void SetCrustTypeValue(bool chkValue, short chkPrice, string Crust_Type)
        {
            int price = int.Parse(Price.Text.ToString());
            if (chkValue)
            {
                price += chkPrice;
                CrustType.Text = Crust_Type;
            }
            else
            {
                price -= chkPrice;
            }

            Price.Text = price.ToString();
        }


       
          
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            SetToppingsValue(chkExtraChees.Checked, Convert.ToInt16(chkExtraChees.Tag), chkExtraChees.Text);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            SetToppingsValue(checkBox2.Checked, Convert.ToInt16(checkBox2.Tag), checkBox2.Text);
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            SetToppingsValue(checkBox3.Checked, Convert.ToInt16(checkBox3.Tag), checkBox3.Text);
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            SetToppingsValue(checkBox6.Checked, Convert.ToInt16(checkBox6.Tag), checkBox6.Text);
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            SetToppingsValue(checkBox5.Checked, Convert.ToInt16(checkBox5.Tag), checkBox5.Text);
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            SetToppingsValue(checkBox4.Checked, Convert.ToInt16(checkBox4.Tag), checkBox4.Text);
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            SetSizeValue(rbSmall.Checked, Convert.ToInt16(rbSmall.Tag) , rbSmall.Text);
        }

        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {
            SetSizeValue(rbMeduim.Checked, Convert.ToInt16(rbMeduim.Tag) , rbMeduim.Text);
        }

        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {
            SetSizeValue(rbLarg.Checked, Convert.ToInt16(rbLarg.Tag), rbLarg.Text);
        }

        private void rbThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            SetCrustTypeValue(rbThinkCrust.Checked, Convert.ToInt16(rbThinkCrust.Tag), rbThinkCrust.Text);
        }

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            SetCrustTypeValue(rbThinCrust.Checked, Convert.ToInt16(rbThinCrust.Tag), rbThinCrust.Text);
        }


        private void TakeOut_CheckedChanged(object sender, EventArgs e)
        {
            SetWhereToEatValue(TakeOut.Checked, Convert.ToInt16(TakeOut.Tag), TakeOut.Text);
        }

        private void EatIn_CheckedChanged(object sender, EventArgs e)
        {
            SetWhereToEatValue(EatIn.Checked, Convert.ToInt16(EatIn.Tag), EatIn.Text);
        }

        private void ReastForm_Click(object sender, EventArgs e)
        {

            chkExtraChees.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;


            EatIn.Checked = true;

            rbThinCrust.Checked=true;

            rbMeduim.Checked = true;

            gbToppings.Enabled = true;
            gbSize.Enabled = true;
            groupBox4.Enabled = true;
            groupBox5.Enabled = true;
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Confirm Order", "Confirm",MessageBoxButtons.OKCancel ,MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success");
                gbToppings.Enabled = false;
                gbSize.Enabled = false;
                groupBox4.Enabled = false;
                groupBox5.Enabled = false;
            }
        }
    }
}
