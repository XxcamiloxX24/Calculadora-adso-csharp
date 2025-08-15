using System;
using System.Windows.Forms;

namespace CalculadoraAdso
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            
            txtPantalla2.Text = txtPantalla2.Text + "0";

        }
        private void btn1_Click(object sender, EventArgs e)
        {
            txtPantalla2.Text = txtPantalla2.Text + "1";
        }
        private void btn2_Click(object sender, EventArgs e)
        {
            txtPantalla2.Text = txtPantalla2.Text + "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtPantalla2.Text = txtPantalla2.Text + "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtPantalla2.Text = txtPantalla2.Text + "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtPantalla2.Text = txtPantalla2.Text + "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txtPantalla2.Text = txtPantalla2.Text + "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtPantalla2.Text = txtPantalla2.Text + "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            txtPantalla2.Text = txtPantalla2.Text + "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtPantalla2.Text = txtPantalla2.Text + "9";
        }

        private void btnSuma_Click(object sender, EventArgs e)
        {
            int signo = txtPantalla1.Text.Length - 1;
            if (txtPantalla1.Text.Contains("+"))
            {
                if (txtPantalla2.Text != "")
                {
                    double valorPantalla1 = Convert.ToDouble(txtPantalla1.Text.Substring(0, signo));
                    double valorPantalla2 = Convert.ToDouble(txtPantalla2.Text);
                    Operacion(valorPantalla1, valorPantalla2, txtPantalla1.Text.Substring(signo));
                }
            } else if(txtPantalla1.Text != "")
            {
                txtPantalla1.Text += "+";
                txtPantalla2.Clear();
            } else
            {
                txtPantalla1.Text = txtPantalla2.Text + "+";
                txtPantalla2.Clear();
            }
            
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            int signo = txtPantalla1.Text.Length - 1;
            if (txtPantalla1.Text.Contains("-"))
            {
                if (txtPantalla1.Text.Substring(0,1) == "-")
                {
                    txtPantalla1.Text += "-";
                    if (txtPantalla2.Text != "")
                    {
                        double valorPantalla1 = Convert.ToDouble(txtPantalla1.Text.Substring(0, signo));
                        double valorPantalla2 = Convert.ToDouble(txtPantalla2.Text);
                        Operacion(valorPantalla1, valorPantalla2, txtPantalla1.Text.Substring(signo));
                    }
                }
                
                if (txtPantalla2.Text != "")
                {
                    double valorPantalla1 = Convert.ToDouble(txtPantalla1.Text.Substring(0, signo));
                    double valorPantalla2 = Convert.ToDouble(txtPantalla2.Text);
                    Operacion(valorPantalla1, valorPantalla2, txtPantalla1.Text.Substring(signo));
                    
                }
                
            }
            else if (txtPantalla1.Text != "")
            {
                txtPantalla1.Text += txtPantalla2.Text + "-";
                txtPantalla2.Clear();
            }
            else
            {
                txtPantalla1.Text = txtPantalla2.Text + "-";
                txtPantalla2.Clear();
            }


        }

        private void btnMultiplicacion_Click(object sender, EventArgs e)
        {
            int signo = txtPantalla1.Text.Length - 1;
            if (txtPantalla1.Text.Contains("*"))
            {
                if(txtPantalla2.Text != "")
                {
                    if (txtPantalla2.Text != "")
                    {
                        double valorPantalla1 = Convert.ToDouble(txtPantalla1.Text.Substring(0, signo));
                        double valorPantalla2 = Convert.ToDouble(txtPantalla2.Text);
                        Operacion(valorPantalla1, valorPantalla2, txtPantalla1.Text.Substring(signo));

                    }
                }
            }
            else if (txtPantalla1.Text != "")
            {
                txtPantalla1.Text += txtPantalla2.Text + "*";
                txtPantalla2.Clear();
            }
            else
            {
                txtPantalla1.Text = txtPantalla2.Text + "*";
                txtPantalla2.Clear();
            }


        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            int signo = txtPantalla1.Text.Length - 1;
            if (txtPantalla1.Text.Contains("/"))
            {

                if (txtPantalla2.Text != "")
                {
                    if (txtPantalla2.Text != "")
                    {
                        double valorPantalla1 = Convert.ToDouble(txtPantalla1.Text.Substring(0, signo));
                        double valorPantalla2 = Convert.ToDouble(txtPantalla2.Text);
                        Operacion(valorPantalla1, valorPantalla2, txtPantalla1.Text.Substring(signo));

                    }
                }
            }
            else if (txtPantalla1.Text != "")
            {
                txtPantalla1.Text += txtPantalla2.Text + "/";
                txtPantalla2.Clear();
            }
            else
            {
                txtPantalla1.Text = txtPantalla2.Text + "/";
                txtPantalla2.Clear();
            }

        }

        private void btnBorrarTodo_Click(object sender, EventArgs e)
        {
            txtPantalla1.Clear();
            txtPantalla2.Clear();
        }

        

        private void btnComa_Click(object sender, EventArgs e)
        {
            if (!txtPantalla2.Text.Contains("."))
            {
                txtPantalla2.Text = txtPantalla2.Text + ".";
            }
        }

        private void btnBorrarUno_Click(object sender, EventArgs e)
        {
            if(txtPantalla2.Text != "")
            {
                var a = txtPantalla2.Text.Remove(txtPantalla2.Text.Length - 1);
                txtPantalla2.Text = a;
            }
        }

        private void btnResultado_Click(object sender, EventArgs e)
        {
            if (txtPantalla2.Text != "" && txtPantalla1.Text != "")
            {
                int signo = txtPantalla1.Text.Length-1;
                double primerValor = Convert.ToDouble(txtPantalla1.Text.Substring(0, signo));
                double segundoValor = Convert.ToDouble(txtPantalla2.Text);
                String operac = txtPantalla1.Text.Substring(signo);
                Operacion(primerValor, segundoValor, operac);
            }
        }
        
        private void Operacion(double primerValor,  double segundoValor, String operac)
        {
            switch (operac)
            {
                case "+":
                    double resultado = primerValor + segundoValor;
                    txtPantalla1.Text = resultado.ToString();
                    txtPantalla2.Clear();
                    break;
                case "-":
                    double resultadoResta = primerValor - segundoValor;
                    txtPantalla1.Text = resultadoResta.ToString();
                    txtPantalla2.Clear();
                    break;
                case "*":
                    double resultadoMulti = primerValor * segundoValor;
                    txtPantalla2.Text = resultadoMulti.ToString();
                    txtPantalla1.Clear();
                    break;
                case "/":
                    decimal resultadoDiv = Convert.ToDecimal(primerValor) / Convert.ToDecimal(segundoValor);
                    if (txtPantalla2.Text == "0")
                    {
                        txtPantalla2.Text = "Error";
                        txtPantalla1.Clear();
                        break;
                    }
                    else
                    {
                        txtPantalla2.Text = resultadoDiv.ToString();
                        txtPantalla1.Clear();
                        break;
                    }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
