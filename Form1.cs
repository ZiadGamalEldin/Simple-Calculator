using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            NumberOfOpenedBrackets = 0;

            //txtScreen.Text = "(2×(2+(3*2())*2))";
            //txtScreen.Text = "1+2";


        }

        private int NumberOfOpenedBrackets;


        class clsCalculator
        {
            private double _LasCalculatedResult;
            public double LastCalculatedResult => _LasCalculatedResult;

            private Stack<double> _Operands;
            private Stack<char> _Operations;

            public clsCalculator()
            {
                _LasCalculatedResult = 0;
                _Operands = new Stack<double>();
                _Operations = new Stack<char>();
            }

            private byte Priority(char C)
            {
                if (C == '×' || C == '÷' || C == '%') return 2;
                else if (C == '+' || C == '-') return 1;
                else return 0;
            }


            private double DoOperation(double Operand1, char Operation, double Operand2)
            {
                switch (Operation)
                {
                    case '+':
                        return Operand1 + Operand2;
                    case '-':
                        return Operand1 - Operand2;
                    case '×':
                        return Operand1 * Operand2;
                    case '÷':
                        if (Operand2 == 0)
                            throw new Exception("Cannot divide by Zero");
                        return Operand1 / Operand2;
                    case '%':
                        return Operand1 % Operand2;
                }

                return 0;
            }


            private bool IsMinusSignNotSubtractSign(byte i, string Expresssion)
            {
                if (Expresssion[i] == '-')
                {
                    if (i == 0) return true;

                    if (!char.IsDigit(Expresssion[i - 1]))
                    {
                        return true;
                    }
                }

                return false;
            }

            public bool CalculateResult(string Expression, ref string ErrorMessage)
            {
                try
                {
                    for (byte i = 0; i < Expression.Length; i++)
                    {
                        char C = Expression[i];

                        if (char.IsDigit(C) || C == '.' || IsMinusSignNotSubtractSign(i, Expression))
                        {
                            string Num = "";
                            Num += C;
                            i++;


                            while (i < Expression.Length && (char.IsDigit(Expression[i]) || Expression[i] == '.'))
                            {

                                Num += Expression[i];
                                i++;

                            }

                            i--;

                            _Operands.Push(double.Parse(Num, CultureInfo.InvariantCulture));
                        }
                        else if (C == '(')
                        {
                            _Operations.Push(C);
                        }
                        else if (C == ')')
                        {
                            while (_Operations.Count > 0 && _Operations.Peek() != '(')
                            {
                                double b = _Operands.Pop();

                                if (_Operations.Peek() == ')')
                                    throw new Exception("Syntax Error");

                                _Operands.Push(DoOperation(_Operands.Pop(), _Operations.Pop(), b));
                            }

                            if (_Operations.Count == 0)
                                throw new Exception("Syntax Error");

                            _Operations.Pop();
                        }
                        else
                        {
                            while (_Operations.Count > 0 && Priority(_Operations.Peek()) >= Priority(C))
                            {
                                double b = _Operands.Pop();
                                _Operands.Push(DoOperation(_Operands.Pop(), _Operations.Pop(), b));
                            }

                            _Operations.Push(C);
                        }
                    }

                    while (_Operations.Count > 0)
                    {
                        double b = _Operands.Pop();
                        _Operands.Push(DoOperation(_Operands.Pop(), _Operations.Pop(), b));
                    }

                    _LasCalculatedResult = _Operands.Pop();
                    return true;
                }
                catch 
                {
                    ErrorMessage = "Syntax Error";
                    return false;
                }
            }

        }



        clsCalculator Calculator = new clsCalculator();

        bool IsOperation(char C)
        {
            switch (C)
            {
                case '+':
                case '-':
                case '×':
                case '÷':
                case '%':
                    return true;
                default:
                    return false;
            }
        }

        private bool IsLeftBracket(char C)
        {
            return C == '(';
        }

        private bool IsRightBracket(char C)
        {
            return C == ')';
        }

        private bool IsBracket(char C)
        {
            return IsLeftBracket(C) || IsRightBracket(C);
        }

        bool EndOfScreenTextIsPoint()
        {
            if (txtScreen.Text == "")
                return false;

            return txtScreen.Text[txtScreen.Text.Length - 1] == '.';
        }
        bool CurrentOperandEqualsZero()
        {
            if (txtScreen.Text == "" || txtScreen.Text[txtScreen.TextLength - 1] == '(' || txtScreen.Text[txtScreen.TextLength - 1] == '(')
                return false;

            string CurrentOperand = "";

            for (int i = txtScreen.Text.Length - 1; i >= 0 && !(IsOperation(txtScreen.Text[i]) || IsBracket(txtScreen.Text[i])); i--)
            {
                CurrentOperand += txtScreen.Text[i];
            }

            if (CurrentOperand != "" && Convert.ToSingle(new string(CurrentOperand.Reverse().ToArray())) == 0)
            {
                return true;
            }
            else
            {

                return false;
            }
        }
        bool CurrentOperandIsFloat()
        {
            if (txtScreen.Text == "")
                return false;

            for (int i = txtScreen.Text.Length - 1; i >= 0 && (!IsOperation(txtScreen.Text[i])); i--)
            {
                if (txtScreen.Text[i] == '.')
                {
                    return true;
                }
            }

            return false;
        }



        bool EndOfScreenTextIsOperation()
        {
            return IsOperation(txtScreen.Text[txtScreen.Text.Length - 1]);
        }

        private void WriteNumberOnScreen(object sender, EventArgs e)
        {


            if (!CurrentOperandEqualsZero() || CurrentOperandIsFloat())
            {
                if (txtScreen.Text != string.Empty && IsRightBracket(txtScreen.Text[txtScreen.Text.Length - 1]))
                {
                    txtScreen.Text += "×";
                }
                txtScreen.Text += ((Button)sender).Tag.ToString();

            }
            else
            {
                txtScreen.Text = txtScreen.Text.Remove(txtScreen.Text.Length - 1) + ((Button)sender).Tag.ToString();
            }

        }

        private bool IsNumber(char C)
        {
            switch (C)
            {
                case '0':
                case '1':
                case '2':
                case '3':
                case '4':
                case '5':
                case '6':
                case '7':
                case '8':
                case '9':
                    return true;
                default:
                    return false;
            }
        }
        private void btnZero_Click(object sender, EventArgs e)
        {
            if (txtScreen.Text == "" || CurrentOperandIsFloat() || EndOfScreenTextIsOperation() || !CurrentOperandEqualsZero())
            {
                txtScreen.Text += ((Button)sender).Tag.ToString();
            }
        }

        private void btnPoint_Click(object sender, EventArgs e)
        {
            if (txtScreen.Text == "")
            {
                txtScreen.Text = "0.";
            }
            else
            {
                if (!EndOfScreenTextIsPoint() && !CurrentOperandIsFloat() && !EndOfScreenTextIsOperation())
                    txtScreen.Text += btnPoint.Tag.ToString();
            }

        }

        private bool EndOfScreeenIsMinusSign()
        {
            if (!string.IsNullOrEmpty(txtScreen.Text))
            {


                if (txtScreen.Text[txtScreen.Text.Length - 1] == '-')
                {
                    if (txtScreen.Text.Length == 1 || txtScreen.Text[txtScreen.Text.Length - 2] == '(')
                    {
                        return true;
                    }
                }
            }
           
            return false;

        }

        private void WriteOperationOnScreen(object sender, EventArgs e)
        {
            Button b = sender as Button;
           
            if (txtScreen.Text != "")
            { 
                if (!EndOfScreenTextIsOperation() && !EndOfScreenTextIsPoint())
                {
                    if (txtScreen.Text[txtScreen.Text.Length - 1] != '(')
                    {
                        txtScreen.Text += b.Tag.ToString();
                    }
                    else if (b.Tag.ToString() == "-")
                    {
                        txtScreen.Text += '-';
                    }
                }
                else if(!EndOfScreeenIsMinusSign())
                txtScreen.Text = txtScreen.Text.Remove(txtScreen.Text.Length - 1) + b.Tag.ToString();
            }
            else if (b.Tag.ToString() == "-")
            {
                txtScreen.Text = "-";
            }
        }

       
        private void btnAC_Click(object sender, EventArgs e)
        {
            txtScreen.Clear();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (txtScreen.Text != "")
            {
                txtScreen.Text = txtScreen.Text.Remove(txtScreen.Text.Length - 1);
            }

            
        }

        private void btnEquals_Click(object sender, EventArgs e)
        {

            string error = "";
            if (Calculator.CalculateResult(txtScreen.Text, ref error))
            {
                txtScreen.Text = Calculator.LastCalculatedResult.ToString();
            }
            else
            {
                MessageBox.Show(error);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtScreen.Text != string.Empty )
            {
                if (char.IsDigit(txtScreen.Text[txtScreen.Text.Length - 1]))
                    txtScreen.Text += "×";
                else if (EndOfScreeenIsMinusSign())
                    txtScreen.Text = txtScreen.Text.Remove(txtScreen.TextLength - 1);
            }
            txtScreen.Text += "(";

            NumberOfOpenedBrackets++;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtScreen.Text == string.Empty || NumberOfOpenedBrackets == 0)
            {
                return;
            }

            if (EndOfScreenTextIsOperation())
            {
                txtScreen.Text = txtScreen.Text.Remove(txtScreen.Text.Length - 1);
            }


            txtScreen.Text += ")";

            NumberOfOpenedBrackets--;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtScreen.Text))
            {
                if (!EndOfScreenTextIsOperation() && !IsLeftBracket(txtScreen.Text[txtScreen.Text.Length-1]))
                {
                    txtScreen.Text += "×";
                }
            }
                    txtScreen.Text += Calculator.LastCalculatedResult;
        }
    }
}