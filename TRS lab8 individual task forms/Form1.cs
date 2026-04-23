using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TRS_lab8_individual_task_forms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            button1.Enabled = false;
            listBox1.Items.Add("Запуск задач...");

            Task t1 = DivideAsync(1, 100, "10");
            Task t2 = DivideAsync(2, 50, "0");
            Task t3 = DivideAsync(3, 30, "5");
            Task t4 = DivideAsync(4, 99, "і");
            Task allTasks = Task.WhenAll(t1, t2, t3, t4);
            try
            {
                listBox1.Items.Add("\nОчікуємо завершення обчислень.");
                await allTasks;
                listBox1.Items.Add("\nУсі задачі виконались без помилок!");
            }
            catch (Exception)
            {
                listBox1.Items.Add("\nПід час виконання виникли помилки:");

                if (allTasks.Exception != null)
                {
                    foreach (var ex in allTasks.Exception.InnerExceptions)
                    {
                        listBox1.Items.Add($"{ex.Message}");
                    }
                }
            }
            finally
            {
                button1.Enabled = true;
                listBox1.Items.Add("Робота завершена.");
            }
        }

        private async Task DivideAsync(int id, int dividend, string divisorInput)
        {
            listBox1.Items.Add($"Задача {id} почала обчислення: {dividend}/{divisorInput}");
            await Task.Delay(1500);
            try
            {
                int divisor = int.Parse(divisorInput);
                int result = dividend / divisor;
                listBox1.Items.Add($"Задача {id} завершена. Результат: {result}");
            }
            catch (FormatException)
            {
                throw new Exception($"Задача {id}: Помилка формату! '{divisorInput}' не є числом!");
            }
            catch (DivideByZeroException)
            {
                throw new Exception($"Задача {id}: Помилка! Ділення на нуль неможливе.");
            }
        }
    }
}
