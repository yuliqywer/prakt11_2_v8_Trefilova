using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr11_2_Trefilova
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void DataGrid(int treugolnikCount)
        {
            //очистка таблицы
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
            dataGridView1.ColumnCount = 3;
            dataGridView1.Columns[0].Name = "Сторона А";
            dataGridView1.Columns[1].Name = "Сторона B";
            dataGridView1.Columns[2].Name = "Сторона C";
            for (int i = 0; i < treugolnikCount; i++)
            {
                dataGridView1.Rows.Add();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                //tr.Clear();
                listBox1.Items.Clear();
                //Заголовок
                listBox1.Items.Add("Результат");
                int count = 0;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    var row = dataGridView1.Rows[i];
                    string strA = row.Cells[0].Value?.ToString() ?? "";
                    string strB = row.Cells[1].Value?.ToString() ?? "";
                    string strC = row.Cells[2].Value?.ToString() ?? "";
                    if (string.IsNullOrWhiteSpace(strA) || string.IsNullOrWhiteSpace(strB) || string.IsNullOrWhiteSpace(strC))
                    {
                        continue;
                    }
                    count++;
                    double a = double.Parse(strA);
                    double b = double.Parse(strB);
                    double c = double.Parse(strC);
                    Treugolnik tri = new Treugolnik(a, b, c);
                    if (tri.IsValid())
                    {
                        double area = tri.GetArea();
                        double perimeter = tri.GetPerimetr();
                        tri.GetMedian(out double cx, out double cy);
                        listBox1.Items.Add($"Треугольник #{count}:");
                        listBox1.Items.Add($"  Стороны: {a} | {b} | {c}");
                        listBox1.Items.Add($"  Периметр: {perimeter:F2}");
                        listBox1.Items.Add($"  Площадь: {area:F2}");
                        listBox1.Items.Add($"  Центроид: ({cx:F2}; {cy:F2})");
                        listBox1.Items.Add("");
                    }
                    else
                    {
                        listBox1.Items.Add($"Треугольник #{count}: ОШИБКА");
                        listBox1.Items.Add($"  Стороны: {a} | {b} | {c}");
                        listBox1.Items.Add($"  Не существует");
                        listBox1.Items.Add("");
                    }
                    if (count == 0)
                    {
                        listBox1.Items.Add("Нет данных!");
                    }
                }
            }
            catch
            {
                listBox1.Text = "Ошибка. Неверный формат данных";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int count = (int)numericUpDown1.Value;
            DataGrid(count);
        }
    }
}
