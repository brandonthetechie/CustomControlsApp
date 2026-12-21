using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomControlsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // -------------------------------------------------------------
            // НАСТРОЙКА ПЕРВОГО КОМПОНЕНТА: Режим "ЧАСЫ" (часы:минуты:секунды)
            // -------------------------------------------------------------
            scrollCalendar1.Min1 = 0; scrollCalendar1.Max1 = 23; // Часы
            scrollCalendar1.Min2 = 0; scrollCalendar1.Max2 = 59; // Минуты
            scrollCalendar1.Min3 = 0; scrollCalendar1.Max3 = 59; // Секунды

            // Устанавливаем начальное время (например: 14:30:00)
            scrollCalendar1.Value1 = 14;
            scrollCalendar1.Value2 = 30;
            scrollCalendar1.Value3 = 0;


            // -------------------------------------------------------------
            // НАСТРОЙКА ВТОРОГО КОМПОНЕНТА: Режим "КАЛЕНДАРЬ" (день.месяц.год)
            // -------------------------------------------------------------
            scrollCalendar2.Min1 = 1; scrollCalendar2.Max1 = 31; // Дни
            scrollCalendar2.Min2 = 1; scrollCalendar2.Max2 = 12; // Месяцы
            scrollCalendar2.Min3 = 2000; scrollCalendar2.Max3 = 2050; // Годы

            // Устанавливаем начальную дату (например: 15.08.2024)
            scrollCalendar2.Value1 = 15;
            scrollCalendar2.Value2 = 8;
            scrollCalendar2.Value3 = 2024;
        }
    }
}
