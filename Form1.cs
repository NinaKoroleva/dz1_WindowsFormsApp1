using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private int[] _source;   
        private readonly object _uiLock = new object();

        public Form1()
        {
            InitializeComponent();
            txtSize.Text = "30";
            txtMin.Text = "0";
            txtMax.Text = "100";
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSize.Text, out int n) || n <= 0)
            {
                MessageBox.Show("Размер массива должен быть положительным числом.");
                return;
            }
            if (!int.TryParse(txtMin.Text, out int min))
            {
                MessageBox.Show("Некорректный min.");
                return;
            }
            if (!int.TryParse(txtMax.Text, out int max))
            {
                MessageBox.Show("Некорректный max.");
                return;
            }
            if (min > max)
            {
                MessageBox.Show("min не может быть больше max.");
                return;
            }

            var rnd = new Random();
            _source = new int[n];
            for (int i = 0; i < n; i++)
                _source[i] = rnd.Next(min, max + 1);

            ShowArray(lbSource, _source);

            lbBubble.Items.Clear();
            lbInsertion.Items.Clear();
            lbQuick.Items.Clear();

            lblBubbleStatus.Text = "Пузырьком: ожидание";
            lblInsertionStatus.Text = "Вставками: ожидание";
            lblQuickStatus.Text = "Быстрая : ожидание";
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            if (_source == null || _source.Length == 0)
            {
                MessageBox.Show("Сначала сгенерируйте массив.");
                return;
            }

            int[] a1 = (int[])_source.Clone();
            int[] a2 = (int[])_source.Clone();
            int[] a3 = (int[])_source.Clone();

            lblBubbleStatus.Text = "Пузырьком: сортировка...";
            lblInsertionStatus.Text = "Вставками: сортировка...";
            lblQuickStatus.Text = "Быстрая : сортировка...";

            var t1 = new Thread(() => RunSort(
                "Пузырьком",
                a1,
                SortAlgorithms.BubbleSort,
                lbBubble,
                lblBubbleStatus));

            var t2 = new Thread(() => RunSort(
                "Вставками",
                a2,
                SortAlgorithms.InsertionSort,
                lbInsertion,
                lblInsertionStatus));

            var t3 = new Thread(() => RunSort(
                "Быстрая ",
                a3,
                SortAlgorithms.QuickSort,
                lbQuick,
                lblQuickStatus));

            t1.IsBackground = true;
            t2.IsBackground = true;
            t3.IsBackground = true;

            t1.Start();
            t2.Start();
            t3.Start();
        }

        private void RunSort(
            string name,
            int[] array,
            Func<int[], SortStats> sortFunc,
            ListBox targetListBox,
            Label statusLabel)
        {
            var sw = Stopwatch.StartNew();
            SortStats stats = sortFunc(array);
            sw.Stop();
            stats.ElapsedMs = sw.Elapsed.TotalMilliseconds;

            BeginInvoke(new Action(() =>
            {
                ShowArray(targetListBox, array);

                statusLabel.Text =
                    $"{name}: готово | Сравнения: {stats.Comparisons}, " +
                    $"Перестановки: {stats.Swaps}, Время: {stats.ElapsedMs:F3} мс";
            }));
        }

        private void ShowArray(ListBox lb, int[] arr)
        {
            lb.BeginUpdate();
            lb.Items.Clear();
            for (int i = 0; i < arr.Length; i++)
                lb.Items.Add($"[{i}] = {arr[i]}");
            lb.EndUpdate();
        }
    }

    public struct SortStats
    {
        public long Comparisons;
        public long Swaps;
        public double ElapsedMs;
    }

    public static class SortAlgorithms
    {
        // пузырьком
        public static SortStats BubbleSort(int[] a)
        {
            SortStats s = new SortStats();
            int n = a.Length;

            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < n - 1 - i; j++)
                {
                    s.Comparisons++;
                    if (a[j] > a[j + 1])
                    {
                        Swap(a, j, j + 1);
                        s.Swaps++;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
            return s;
        }

 
        public static SortStats InsertionSort(int[] a)
        {
            SortStats s = new SortStats();

            for (int i = 1; i < a.Length; i++)
            {
                int key = a[i];
                int j = i - 1;


                while (j >= 0)
                {
                    s.Comparisons++;
                    if (a[j] > key)
                    {
                        a[j + 1] = a[j]; 
                        s.Swaps++;
                        j--;
                    }
                    else break;
                }

                a[j + 1] = key;

            }

            return s;
        }

        // рекурсивный
        public static SortStats QuickSort(int[] a)
        {
            SortStats s = new SortStats();
            QuickSortImpl(a, 0, a.Length - 1, ref s);
            return s;
        }

        private static void QuickSortImpl(int[] a, int left, int right, ref SortStats s)
        {
            int i = left, j = right;
            int pivot = a[(left + right) / 2];

            while (i <= j)
            {
                while (true)
                {
                    s.Comparisons++;
                    if (a[i] < pivot) i++;
                    else break;
                }

                while (true)
                {
                    s.Comparisons++;
                    if (a[j] > pivot) j--;
                    else break;
                }

                if (i <= j)
                {
                    if (i != j)
                    {
                        Swap(a, i, j);
                        s.Swaps++;
                    }
                    i++;
                    j--;
                }
            }

            if (left < j) QuickSortImpl(a, left, j, ref s);
            if (i < right) QuickSortImpl(a, i, right, ref s);
        }

        private static void Swap(int[] a, int i, int j)
        {
            int tmp = a[i];
            a[i] = a[j];
            a[j] = tmp;
        }
    }
}