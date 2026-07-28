using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFirst
{
    public partial class Form1 : Form
    {
        int Sum = 0;
        int Number = 0;
        enum enOperators
        {
            Addition = 0,
            Subtraction = 1,
            Multiplication = 2,
            Division = 3,
            Modulus = 4
        };
        enOperators LastOperator;
        public Form1()
        {
            InitializeComponent();
            
        }
        static int Sumation(int Number, int Sum, enOperators LastOperator)
        {
            switch (LastOperator)
            {
                case enOperators.Addition:
                    {
                        Sum += Number;
                        break;
                    }
                case enOperators.Subtraction:
                    {
                        Sum -= Number;
                        break;
                    }
                case enOperators.Multiplication:
                    {
                        Sum *= Number;
                        break;
                    }
                case enOperators.Division:
                    {
                        Sum /= Number;
                        break;
                    }
                case enOperators.Modulus:
                    {
                        Sum %= Number;
                        break;
                    }

            }
            return Sum;

        }








        //private void Number0(object sender, EventArgs e)
        //{
        //    SumationBox.Text += "0";
        //    Number += 0;
        //    Number *= 10;
        //}

        //private void Number1(object sender, EventArgs e)
        //{
        //    SumationBox.Text += "1";
        //    Number += 1;
        //    Number *= 10;

        //}

        //private void Number2(object sender, EventArgs e)
        //{
        //    SumationBox.Text += "2";
        //    Number += 2;
        //    Number *= 10;

        //}

        //private void Number3(object sender, EventArgs e)
        //{
        //    SumationBox.Text += "3";
        //    Number += 3;
        //    Number *= 10;

        //}

        //private void Number4(object sender, EventArgs e)
        //{
        //    SumationBox.Text += "4";
        //    Number += 4;
        //    Number *= 10;

        //}

        //private void Number5(object sender, EventArgs e)
        //{
        //    SumationBox.Text += "5";
        //    Number += 5;
        //    Number *= 10;

        //}

        //private void Number6(object sender, EventArgs e)
        //{
        //    SumationBox.Text += "6";
        //    Number += 6;
        //    Number *= 10;

        //}

        //private void Number7(object sender, EventArgs e)
        //{
        //    SumationBox.Text += "7";
        //    Number += 7;
        //    Number *= 10;

        //}

        //private void Number8(object sender, EventArgs e)
        //{
        //    SumationBox.Text += "8";
        //    Number += 8;
        //    Number *= 10;

        //}

        //private void Number9(object sender, EventArgs e)
        //{
        //    SumationBox.Text += "9";
        //    Number += 9;
        //    Number *= 10;

        //}

        //private void EqualOperator(object sender, EventArgs e)
        //{
        //    SumationBox.Text = Convert.ToString(Sum);
        //}

        //private void AdditionOperator(object sender, EventArgs e)
        //{
        //    LastOperator = enOperators.Addition;
        //    SumationBox.Text += " + ";
        //    Sum = Sumation(Number, Sum, LastOperator);

        //}

        //private void SubtractOperator(object sender, EventArgs e)
        //{
        //    LastOperator = enOperators.Subtraction;
        //    SumationBox.Text += " - ";
        //    Sum = Sumation(Number, Sum, LastOperator);

        //}

        //private void MultiplicationOperator(object sender, EventArgs e)
        //{
        //    LastOperator = enOperators.Multiplication;
        //    SumationBox.Text += " * ";
        //    Sum = Sumation(Number, Sum, LastOperator);

        //}

        //private void DivisionOperator(object sender, EventArgs e)
        //{
        //    LastOperator = enOperators.Division;
        //    SumationBox.Text += " ÷ ";
        //    Sum = Sumation(Number, Sum, LastOperator);

        //}

        //private void MoudulsOperator(object sender, EventArgs e)
        //{
        //    LastOperator = enOperators.Modulus;

        //    SumationBox.Text += " % ";
        //    Sum = Sumation(Number, Sum, LastOperator);


        //}

        //private void DeleteOperator(object sender, EventArgs e)
        //{

        //}

        //private void DeleteAllOperator(object sender, EventArgs e)
        //{

        //}
    }
}
