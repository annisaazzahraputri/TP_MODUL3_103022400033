using System;
using System.Windows.Forms;

namespace TP_MODUL3_103022400033
{
    public partial class Form1 : Form
    {
        int angka1 = 0;
        int angka2 = 0;
        string operasi = "";

        public Form1()
        {
            InitializeComponent();

            btn1.Click += (s, e) => TambahAngka("1");
            btn2.Click += (s, e) => TambahAngka("2");
            btn3.Click += (s, e) => TambahAngka("3");
            btn4.Click += (s, e) => TambahAngka("4");
            btn5.Click += (s, e) => TambahAngka("5");
            btn6.Click += (s, e) => TambahAngka("6");
            btn7.Click += (s, e) => TambahAngka("7");
            btn8.Click += (s, e) => TambahAngka("8");
            btn9.Click += (s, e) => TambahAngka("9");
            btn0.Click += (s, e) => TambahAngka("0");

            btnPlus.Click += (s, e) => PilihOperasi("+");
            btnMinus.Click += (s, e) => PilihOperasi("-");
            btnKali.Click += (s, e) => PilihOperasi("*");
            btnBagi.Click += (s, e) => PilihOperasi("/");

            btnEqual.Click += BtnEqual_Click;
        }

        void TambahAngka(string angka)
        {
            if (labelOutput.Text == "0")
                labelOutput.Text = angka;
            else
                labelOutput.Text += angka;
        }

        void PilihOperasi(string op)
        {
            angka1 = int.Parse(labelOutput.Text);
            operasi = op;
            labelOutput.Text = "0";
        }

        void BtnEqual_Click(object? sender, EventArgs e)
        {
            angka2 = int.Parse(labelOutput.Text);
            int hasil = 0;

            if (operasi == "+")
                hasil = angka1 + angka2;
            else if (operasi == "-")
                hasil = angka1 - angka2;
            else if (operasi == "*")
                hasil = angka1 * angka2;
            else if (operasi == "/")
                hasil = angka1 / angka2;

            labelOutput.Text = hasil.ToString();
        }
    }
}