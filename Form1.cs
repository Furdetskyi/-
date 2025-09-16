using System;
using System.ComponentModel;
using System.Threading;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {

        // Внутрішні змінні
        int[] array;      // оригінальний масив
        int[] arrayBub;   // для сортування бульбашкою
        int[] arrayIns;   // для сортування вставками
        int[] arraySel;   // для сортування вибором

        TimeSpan tsBubble;
        TimeSpan tsIns;
        TimeSpan tsSel;

        bool fCancelBub;
        bool fCancelIns;
        bool fCancelSel;

        public Form1()
        {
            InitializeComponent();
            textBox1.Text = "";
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            progressBar1.Value = 0;
            progressBar2.Value = 0;
            progressBar3.Value = 0;
            Active(false);
            fCancelBub = fCancelIns = fCancelSel = false;
         
        }

        // Відображення масиву у ListBox
        private void DisplayArray(int[] A, ListBox LB)
        {
            LB.Items.Clear();
            for (int i = 0; i < A.Length; i++)
                LB.Items.Add(A[i]);
        }

        // Активація/деактивація елементів керування
        private void Active(bool active)
        {
            label2.Enabled = active;
            label3.Enabled = active;
            label4.Enabled = active;
            label5.Enabled = active;
            label6.Enabled = active;
            label7.Enabled = active;
            listBox1.Enabled = active;
            listBox2.Enabled = active;
            listBox3.Enabled = active;
            progressBar1.Enabled = active;
            progressBar2.Enabled = active;
            progressBar3.Enabled = active;
            button2.Enabled = active;
            button3.Enabled = active;
        }

        // --- Потоки ---
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            Random rnd = new Random();
            int n = Convert.ToInt32(textBox1.Text);

            array = new int[n];
            arrayBub = new int[n];
            arrayIns = new int[n];
            arraySel = new int[n];

            for (int i = 0; i < n; i++)
            {
                Thread.Sleep(1);
                array[i] = rnd.Next(1, n + 1);
                arrayBub[i] = arraySel[i] = arrayIns[i] = array[i];
                backgroundWorker1.ReportProgress((i * 100) / n);
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            button1.Text = "Generate array " + e.ProgressPercentage + "%";
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            button1.Text = "Generate array";
            Active(true);
            DisplayArray(arrayBub, listBox1);
            DisplayArray(arrayIns, listBox2);
            DisplayArray(arraySel, listBox3);
        }

        private void backgroundWorker2_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (!fCancelBub) DisplayArray(arrayBub, listBox1);
        }

        private void backgroundWorker2_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            label5.Text = e.ProgressPercentage + "%";
            progressBar1.Value = e.ProgressPercentage;
        }

        private void backgroundWorker2_DoWork(object sender, DoWorkEventArgs e)
        {
            int x;
            tsBubble = new TimeSpan(DateTime.Now.Ticks);

            for (int i = 0; i < arrayBub.Length; i++)
            {
                Thread.Sleep(1);
                for (int j = arrayBub.Length - 1; j > i; j--)
                {
                    if (arrayBub[j - 1] > arrayBub[j])
                    {
                        x = arrayBub[j];
                        arrayBub[j] = arrayBub[j - 1];
                        arrayBub[j - 1] = x;
                    }
                }
                backgroundWorker2.ReportProgress((i * 100) / arrayBub.Length);
                if (backgroundWorker2.CancellationPending)
                {
                    fCancelBub = true;
                    break;
                }
            }
        }

        private void backgroundWorker3_DoWork(object sender, DoWorkEventArgs e)
        {
            int x, i, j;
            tsIns = new TimeSpan(DateTime.Now.Ticks);

            for (i = 0; i < arrayIns.Length; i++)
            {
                Thread.Sleep(1);
                x = arrayIns[i];
                for (j = i - 1; j >= 0 && arrayIns[j] > x; j--)
                    arrayIns[j + 1] = arrayIns[j];
                arrayIns[j + 1] = x;
                backgroundWorker3.ReportProgress((i * 100) / arrayIns.Length);
                if (backgroundWorker3.CancellationPending)
                {
                    fCancelIns = true;
                    break;
                }
            }
        }

        private void backgroundWorker3_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            label6.Text = e.ProgressPercentage + "%";
            progressBar2.Value = e.ProgressPercentage;
        }

        private void backgroundWorker3_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (!fCancelIns) DisplayArray(arrayIns, listBox2);
        }

        private void backgroundWorker4_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (!fCancelSel) DisplayArray(arraySel, listBox3);
        }

        private void backgroundWorker4_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            label7.Text = e.ProgressPercentage + "%";
            progressBar3.Value = e.ProgressPercentage;
        }

        private void backgroundWorker4_DoWork(object sender, DoWorkEventArgs e)
        {
            int i, j, k;
            int x;
            tsSel = new TimeSpan(DateTime.Now.Ticks);

            for (i = 0; i < arraySel.Length; i++)
            {
                Thread.Sleep(1);
                k = i;
                x = arraySel[i];
                for (j = i + 1; j < arraySel.Length; j++)
                    if (arraySel[j] < x)
                    {
                        k = j;
                        x = arraySel[j];
                    }
                arraySel[k] = arraySel[i];
                arraySel[i] = x;
                backgroundWorker4.ReportProgress((i * 100) / arraySel.Length);
                if (backgroundWorker4.CancellationPending)
                {
                    fCancelSel = true;
                    break;
                }
            }
        }

        // --- Кнопки ---
        private void button1_Click(object sender, EventArgs e)
        {
            // Деактивувати деякі елементи керування
            Active(false);
            // Налаштувати мітки
            label5.Text = "";

            label6.Text = "";
            label7.Text = "";
            // Запустити генерування масиву в потоці
            if (!backgroundWorker1.IsBusy)
                backgroundWorker1.RunWorkerAsync();// згенерувати подію DoWork
        }
    

        private void button2_Click(object sender, EventArgs e)
        {
            // Деактивувати кнопку генерування масиву
            button1.Enabled = false;
            // Запуск методів сортування у потоках
            if (!backgroundWorker2.IsBusy)
                backgroundWorker2.RunWorkerAsync();
            if (!backgroundWorker3.IsBusy)
                backgroundWorker3.RunWorkerAsync();
            if (!backgroundWorker4.IsBusy)
                backgroundWorker4.RunWorkerAsync();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                backgroundWorker2.CancelAsync(); // зупинити сортування бульбашкою
                backgroundWorker3.CancelAsync(); // зупинити сортування вставками
                backgroundWorker4.CancelAsync(); // зупинити сортування вибором
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
